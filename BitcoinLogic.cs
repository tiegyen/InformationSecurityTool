using System;
using System.Security.Cryptography;

namespace InformationSecurityTool
{
	public static class BitcoinLogic
	{
		/// <summary>
		/// Bước 1: Sinh Private Key (32-byte ngẫu nhiên an toàn)
		/// Trả về chuỗi định dạng Hex.
		/// </summary>
		public static string GeneratePrivateKey()
		{
			byte[] privateKeyBytes = new byte[32];
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(privateKeyBytes);
			}
			return Convert.ToHexString(privateKeyBytes);
		}

		/// <summary>
		/// Bước 2: Mô phỏng tạo Public Key (Băm SHA-256 từ Private Key theo yêu cầu Mock)
		/// Trả về chuỗi định dạng Hex.
		/// </summary>
		public static string DerivePublicKey(string privateKeyHex)
		{
			if (string.IsNullOrWhiteSpace(privateKeyHex)) return string.Empty;

			try
			{
				byte[] privateKeyBytes = Convert.FromHexString(privateKeyHex);
				using (var sha256 = SHA256.Create())
				{
					byte[] pubKeyBytes = sha256.ComputeHash(privateKeyBytes);
					return Convert.ToHexString(pubKeyBytes);
				}
			}
			catch
			{
				return "Lỗi định dạng Hex đầu vào!";
			}
		}

		/// <summary>
		/// Bước 3: Mô phỏng tạo Address (Băm SHA-256 từ Public Key để tạo chuỗi giống Base58Check)
		/// </summary>
		public static string DeriveAddress(string publicKeyHex)
		{
			if (string.IsNullOrWhiteSpace(publicKeyHex)) return string.Empty;

			try
			{
				byte[] pubKeyBytes = Convert.FromHexString(publicKeyHex);
				using (var sha256 = SHA256.Create())
				{
					byte[] addressBytes = sha256.ComputeHash(pubKeyBytes);

					// Giả lập mã hóa Base58 (bỏ các ký tự dễ nhầm lẫn)
					string mockBase58 = Convert.ToBase64String(addressBytes)
						.Replace("+", "").Replace("/", "").Replace("=", "")
						.Replace("0", "o").Replace("O", "o").Replace("l", "L").Replace("I", "i");

					// Thêm '1' ở đầu cho giống định dạng P2PKH (Legacy)
					return "1" + mockBase58;
				}
			}
			catch
			{
				return "Lỗi định dạng Hex đầu vào!";
			}
		}
	}
}