namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayImageChecker
    {
        public static string Validate(byte[] content, int maxBytes = 2 * 1024 * 1024)
        {
            if (content == null || content.Length == 0)
            {
                return "请上传统一背景图";
            }
            if (content.Length > maxBytes)
            {
                return "图片不能超过 2MB";
            }
            int width;
            int height;
            if (IsPng(content))
            {
                width = ReadInt32BigEndian(content, 16);
                height = ReadInt32BigEndian(content, 20);
            }
            else if (IsJpeg(content) && TryReadJpegSize(content, out width, out height))
            {
            }
            else
            {
                return "仅支持 PNG 或 JPG";
            }
            if (width < 1020 || height < 643)
            {
                return "图片尺寸不能小于 1020×643";
            }
            return null;
        }

        private static bool IsPng(byte[] content)
        {
            return content.Length >= 24
                && content[0] == 0x89 && content[1] == 0x50 && content[2] == 0x4E && content[3] == 0x47;
        }

        private static bool IsJpeg(byte[] content)
        {
            return content.Length >= 4 && content[0] == 0xFF && content[1] == 0xD8;
        }

        private static int ReadInt32BigEndian(byte[] content, int offset)
        {
            return (content[offset] << 24) | (content[offset + 1] << 16) | (content[offset + 2] << 8) | content[offset + 3];
        }

        private static bool TryReadJpegSize(byte[] content, out int width, out int height)
        {
            width = 0;
            height = 0;
            var index = 2;
            while (index + 8 < content.Length)
            {
                if (content[index] != 0xFF)
                {
                    return false;
                }
                var marker = content[index + 1];
                if (IsStartOfFrame(marker))
                {
                    height = (content[index + 5] << 8) | content[index + 6];
                    width = (content[index + 7] << 8) | content[index + 8];
                    return true;
                }
                if (marker == 0x01 || (marker >= 0xD0 && marker <= 0xD9))
                {
                    index += 2;
                    continue;
                }
                var length = (content[index + 2] << 8) | content[index + 3];
                if (length < 2)
                {
                    return false;
                }
                index += 2 + length;
            }
            return false;
        }

        private static bool IsStartOfFrame(byte marker)
        {
            return marker >= 0xC0 && marker <= 0xCF && marker != 0xC4 && marker != 0xC8 && marker != 0xCC;
        }
    }
}
