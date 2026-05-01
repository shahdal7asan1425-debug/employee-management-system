using Microsoft.AspNetCore.Http;
namespace Services
{
    public class img_Services
    {
       
            public readonly string DesktopPath =
        //Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),"Skin_Test");

        Path.Combine(Directory.GetCurrentDirectory(), "WWWroot", "Skin_Files");




            private void FolderExists()
            {
                if (!Directory.Exists(DesktopPath))
                    Directory.CreateDirectory(DesktopPath);
            }

            public string Upload_Image(IFormFile file)
            {
                FolderExists();
                if (file == null || file.Length == 0)
                    return null;
                long max_size = 5 * 1024 * 1024;
                if (file.Length > max_size)
                    throw new Exception("The file Too Large,max size is 5Mb");
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(file.FileName).ToLower();

                if (!allowed.Contains(ext))
                    throw new Exception("Not Allowed");
                var imagename = $"SH{Guid.NewGuid()}{ext}"; //تكوينة اسم الملف هون 
                var path = Path.Combine(DesktopPath, imagename);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                return imagename;
            }
        }

    }

