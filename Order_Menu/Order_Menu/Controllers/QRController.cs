using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System;
using System.IO;
namespace Order_Menu.Controllers
{
    public class QRController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Generate(int tableId)
        {
            string url = Url.Action("Order", "Table", new { tableId = tableId }, Request.Scheme)
                 ?? throw new InvalidOperationException("Không tạo được URL cho bàn này"); 

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var pngByteQRCode = new PngByteQRCode(qrData);
            byte[] qrCodeAsPng = pngByteQRCode.GetGraphic(20);

            string base64Image = Convert.ToBase64String(qrCodeAsPng);
            string imageUrl = $"data:image/png;base64,{base64Image}";

            // Trả ra chuỗi base64 ảnh để dùng trong thẻ <img>
            return Content(imageUrl);
        }
        [HttpGet]
        public IActionResult DownloadQR(int tableId)
        {
            // Tạo URL dẫn tới bàn cụ thể
            string url = Url.Action("Order", "Table", new { tableId = tableId }, Request.Scheme)!;

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var pngByteQRCode = new PngByteQRCode(qrData);
            byte[] qrCodeAsPng = pngByteQRCode.GetGraphic(20);

            string fileName = $"Table_{tableId}_QR.png";
            return File(qrCodeAsPng, "image/png", fileName);
        }
    }
}
