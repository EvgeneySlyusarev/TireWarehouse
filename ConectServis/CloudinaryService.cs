using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace TireWarehouse.ConectServis
{
    public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService()
        {
            var account = new Account(
                "dloj34q6z", // Cloud Name
                "139247745959491", // API Key
                "QnCSPzGKANCXeOKX_Ao5sX-Ae1c" // API Secret
            );

            _cloudinary = new Cloudinary(account)
            {
                Api = { Secure = true }
            };
        }
        public async Task<string> UploadImageAsync(string filePath)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(filePath),
                UseFilename = true,
                UniqueFilename = false,
                Overwrite = true
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                return uploadResult.SecureUrl.ToString();
            else
                throw new Exception("Upload failed: " + uploadResult.Error?.Message);
        }
    }
}
