using KSHOP1.BLL.Services.Classes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    //[Authorize(Roles = "Admin,SuperAdmain")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }
        [HttpGet("PDF-Produt")]
        public IActionResult GetPdfProductReport()
        {
            var pdfBytes = _reportService.GenerateProductReport();
            return File(pdfBytes, "application/pdf", "Ecom_Products.pdf");
        }

        }
}
