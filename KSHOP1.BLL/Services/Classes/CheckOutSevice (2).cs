using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.DTOs.Responses;
using KSHOP1.DAL.Models;
using KSHOP1.DAL.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.BLL.Services.Classes
{
    public class CheckOutSevice : ICheckOutSevice
    {
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IEmailSender _emailSender;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductRepository _productRepository;

        public CheckOutSevice(ICartRepository cartRepository, IOrderRepository orderRepository,IEmailSender emailSender,IOrderItemRepository orderItemRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
            _emailSender = emailSender;
            _orderItemRepository = orderItemRepository;
            _productRepository = productRepository;
        }

        public async Task<bool> HandlePaymentSuccessAsync(int orderId)
        {
            var order =await _orderRepository.GetUserByOrderIdAsync(orderId);
            var subject= "";
            var body = "";

            if ( order.paymentMethod == DAL.Models.PaymentMethod.Visa)
            {
                order.Status = OrderStatus.Approved;

                var cartItems = await _cartRepository.GetCartByUserIdAsync(order.UserId);
                var orderItems = new List<OrderItem>();
                var productUpdate = new List<(int productId, int Quantity)>();

                foreach (var item in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Count,
                        Price = item.Product.Price,
                        TotalPrice = item.Product.Price * item.Count
                    };
                    orderItems.Add(orderItem);
                    productUpdate.Add((item.ProductId, item.Count));

                }
                await _orderItemRepository.AddRangeAsync(orderItems);
                await _productRepository.DecreasQuantityAsync(productUpdate);


                subject = "Payment Successful - Ecom";
                body = $"<h1>Thank you for your purchase!</h1>" +
                    $"<p>Your payment for order {order.Id}has been processed successfully.</p>" +
                    $"<p>Total Amount: ${order.TotalAmount}</p>";
            }
            else if (order.paymentMethod == DAL.Models.PaymentMethod.Cash)
            {
                order.Status = OrderStatus.Approved;
                subject = "Order Placed successfully - Ecom";
                body = $"<h1>Thank you for your purchase!</h1>" +
                    $"<p>Your order {order.Id}has been placed successfully.</p>" +
                    $"<p>Total Amount: ${order.TotalAmount}</p>" +
                    $"<p>Please prepare the payment upon delivery.</p>";
            }
            await _emailSender.SendEmailAsync(order.User.Email, subject, body);
            return true;

        }

        public async Task<CheckOutResponse> ProcessPaymentAsync(CheckOutRequest checkOutRequest, string userId, HttpRequest Request)
        {
            var cartItems =await _cartRepository.GetCartByUserIdAsync(userId);
            if (!cartItems.Any())
            {
                return new CheckOutResponse
                {
                    Success = false, 
                    Message = "Cart is empty."
                };
            }
            Order order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                paymentMethod = checkOutRequest.paymentMethod,
                TotalAmount = cartItems.Sum(ci => ci.Product.Price * ci.Count),
               
            };
            await _orderRepository.AddOrderAsync(order);
            await _cartRepository.ClearCartAsync(userId);

            if (checkOutRequest.paymentMethod == DAL.Models.PaymentMethod.Cash)
            {
                return new CheckOutResponse
                {
                    Success = true,
                    Message = "Order placed successfully. Pay on delivery."
                };
            }
            if (checkOutRequest.paymentMethod == DAL.Models.PaymentMethod.Visa)
            {
                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {

                    },
                    Mode = "payment",
                    SuccessUrl = $"{Request.Scheme}://{Request.Host}/api/Customer/CheckOuts/Success/{order.Id}",
                    CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
                };
                foreach (var item in cartItems)
                {
                    options.LineItems.Add(new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.Product.Name,
                                Description = item.Product.Description,
                            },
                            UnitAmount = (long)item.Product.Price,


                        },
                        Quantity = item.Count,
                    });
                }

                var service = new SessionService();
                var session = service.Create(options);
                order.SessionId = session.Id;

                return new CheckOutResponse
                {
                    Success = true,
                    Message = "Payment Session Created Successfully.",
                    Url = session.Url,
                    PaymentId= session.Id

                };
            }
            return new CheckOutResponse
            {
                Success = false,
                Message = "Invalid payment method."
                
            };
        }
    }

}