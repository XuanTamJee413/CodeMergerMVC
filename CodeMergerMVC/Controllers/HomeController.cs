using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CodeMerger.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [RequestSizeLimit(100_000_000)] // Giới hạn upload 100MB (tùy chỉnh)
        public async Task<IActionResult> MergeFiles(List<IFormFile> files, string folderName)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest("Không có file nào được gửi lên.");
            }

            var stringBuilder = new StringBuilder();

            foreach (var file in files)
            {
                // Lấy đường dẫn tương đối (do JS gửi lên trong IFormFile.FileName thường chỉ là tên file, 
                // nhưng với webkitdirectory, ta sẽ xử lý path ở client và gửi qua header hoặc xử lý tên file)
                // Lưu ý: Khi dùng FormData, trình duyệt hiện đại gửi 'FileName' chứa cả đường dẫn tương đối nếu dùng webkitdirectory.

                string filePath = file.FileName;

                // Format Header
                stringBuilder.AppendLine($"/* --- File: {filePath} --- */");

                try
                {
                    // Đọc nội dung file
                    using (var reader = new StreamReader(file.OpenReadStream()))
                    {
                        var content = await reader.ReadToEndAsync();
                        stringBuilder.AppendLine(content);
                    }
                }
                catch (Exception ex)
                {
                    stringBuilder.AppendLine($"[Lỗi đọc file: {ex.Message}]");
                }

                // Format Footer
                stringBuilder.AppendLine($"/* --- End File: {filePath} --- */");
                stringBuilder.AppendLine(); // Dòng trống ngăn cách
            }

            // Tạo tên file tải về
            string downloadName = string.IsNullOrWhiteSpace(folderName)
                ? "merge_code.txt"
                : $"merge_code_{folderName}.txt";

            // Chuyển đổi sang byte array
            var fileBytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());

            // Trả về file
            return File(fileBytes, "text/plain", downloadName);
        }
    }
}