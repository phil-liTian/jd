namespace Mc.ClientUser.MP.HostApi
{
    public static class FormFileExtensions
    {
        /// <summary>
        /// 保存文件到本地
        /// </summary>
        /// <param name="formFile"></param>
        public static async Task SaveAsAsync(this IFormFile formFile, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(fileStream);
            fileStream.Flush();
        }

        /// <summary>
        /// 保存文件到本地
        /// </summary>
        /// <param name="formFile"></param>
        public static void SaveAs(this IFormFile formFile, string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            formFile.CopyTo(fileStream);
            fileStream.Flush();
        }
    }
}
