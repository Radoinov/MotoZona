namespace MotoZona.Web.Helpers
{
    // Записва качена снимка в папката wwwroot/images/...
    public static class ImageHelper
    {
        private static readonly string[] allowed = { ".jpg", ".jpeg", ".png", ".webp" };

        public static bool IsValid(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return false;
            string ext = Path.GetExtension(file.FileName).ToLower();
            return allowed.Contains(ext) && file.Length <= 5 * 1024 * 1024;
        }

        // Връща пътя до снимката, например "/images/motors/abc.jpg"
        public static async Task<string> SaveAsync(IFormFile file, IWebHostEnvironment env, string folder)
        {
            string ext = Path.GetExtension(file.FileName).ToLower();
            string fileName = Guid.NewGuid().ToString() + ext;
            string dir = Path.Combine(env.WebRootPath, "images", folder);
            Directory.CreateDirectory(dir);

            using (var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return "/images/" + folder + "/" + fileName;
        }
    }
}
