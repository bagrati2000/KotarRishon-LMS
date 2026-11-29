using AuthWithAdmin.Server.Data;
using Microsoft.AspNetCore.Mvc;

namespace AuthWithAdmin.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MediaController : ControllerBase
{
    private readonly FilesManage _filesManage;

    public MediaController(FilesManage filesManage)
    {
        _filesManage = filesManage;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile([FromBody] string imageBase64)
    {
        string fileName = await _filesManage.SaveFile(imageBase64, "png", "UploadedFiles");
        return Ok(fileName);
    }
    
    [HttpPost("deleteImages")]
    public IActionResult DeleteImages([FromBody] List<string> images)
    {
        foreach (string img in images)
        {
            _filesManage.DeleteFile(img, "UploadedFiles");
        }
        return Ok("deleted");
    }
    
    [HttpPost("upload-file")]
    public async Task<IActionResult> UploadAttachment([FromBody] UploadFileDto data)
    {
        // קביעת סיומת הקובץ לפי השם המקורי
        string extension = "pdf"; // ברירת מחדל
        if (!string.IsNullOrEmpty(data.FileName))
        {
            var ext = Path.GetExtension(data.FileName).TrimStart('.').ToLower();
            if (ext == "pdf" || ext == "doc" || ext == "docx")
                extension = ext;
        }

        string fileName = await _filesManage.SaveRawFile(data.Base64, extension, "UploadedFiles");
        return Ok(fileName);
    }

    public class UploadFileDto
    {
        public string Base64 { get; set; } = "";
        public string FileName { get; set; } = "";
    }
}