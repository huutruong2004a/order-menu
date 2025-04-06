using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Menu.Models;
using QRCoder;
using System;
using System.IO;
namespace Order_Menu.Areas.Admin.Controllers
{

    public class QRController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Generate(int tableId)
        {
            string url = Url.Action("HomeCustomer", "Table", new { Id = tableId }, Request.Scheme)
                             ?? throw new InvalidOperationException("Không tạo được URL cho bàn này");

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var pngByteQRCode = new PngByteQRCode(qrData);
            byte[] qrCodeAsPng = pngByteQRCode.GetGraphic(20);

            return File(qrCodeAsPng, "image/png");
        }

        [HttpGet]
        public IActionResult DownloadQR(int tableId)
        {
            // Tạo URL dẫn tới bàn cụ thể
            string url = Url.Action("HomeCustomer", "Table", new { Id = tableId }, Request.Scheme)!;

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var pngByteQRCode = new PngByteQRCode(qrData);
            byte[] qrCodeAsPng = pngByteQRCode.GetGraphic(20);

            string fileName = $"Table_{tableId}_QR.png";
            return File(qrCodeAsPng, "image/png", fileName);
        }
    }
}
