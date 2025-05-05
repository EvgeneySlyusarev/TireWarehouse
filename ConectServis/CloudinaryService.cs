using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace TireWarehouse.ConectServis
{

    public class CloudinaryUploadResult
    {
        public required string SecureUrl { get; set; }
        public required string PublicId { get; set; }
    }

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
        public async Task<CloudinaryUploadResult> UploadImageAsync(string filePath)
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
            {
                return new CloudinaryUploadResult
                {
                    SecureUrl = uploadResult.SecureUrl?.ToString() ?? "",
                    PublicId = uploadResult.PublicId
                };
            }
            else
            {
                throw new Exception("Upload failed: " + uploadResult.Error?.Message);
            }
        }


        public async Task<bool> DeleteImageAsync(string publicId)
        {
            var deletionParams = new DeletionParams(publicId);
            var deletionResult = await _cloudinary.DestroyAsync(deletionParams);

            return deletionResult.Result == "ok";
        }

    }
}
