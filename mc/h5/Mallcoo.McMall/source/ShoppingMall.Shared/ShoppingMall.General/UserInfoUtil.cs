using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    /// <summary>
    /// 用户信息帮助类
    /// </summary>
    public class UserInfoUtil
    {
        /// <summary>
        /// 获取详细地址字符串
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static string GetDetailAddress(Order order)
        {
            return GetDetailAddress(order.Province, order.City, order.District, order.ReceiveAddress);
        }

        /// <summary>
        /// 获取详细地址字符串
        /// </summary>
        /// <returns></returns>
        public static string GetDetailAddress(UserAddress userAddress)
        {
            return GetDetailAddress(userAddress.Province, userAddress.City, userAddress.District, userAddress.Address);
        }

        /// <summary>
        /// 拼接详细地址字符串
        /// </summary>
        /// <param name="province"></param>
        /// <param name="city"></param>
        /// <param name="district"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        public static string GetDetailAddress(string province, string city, string district, string address)
        {
            var arr = new List<string>();
            if (!string.IsNullOrWhiteSpace(province))
            {
                arr.Add(province);
            }
            if (!string.IsNullOrWhiteSpace(city))
            {
                arr.Add(city);
            }
            if (!string.IsNullOrWhiteSpace(district))
            {
                arr.Add(district);
            }
            if (!string.IsNullOrWhiteSpace(address))
            {
                arr.Add(address);
            }
            return string.Join(",", arr);
        }

        /// <summary>
        /// 拼接详细地址字符串（带联系人姓名和电话）
        /// </summary>
        /// <param name="province"></param>
        /// <param name="city"></param>
        /// <param name="district"></param>
        /// <param name="address"></param>
        /// <param name="contact"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static string GetDetailAddressAndMobile(string province, string city, string district, string address, string contact, string mobile)
        {
            string detailAddress = GetDetailAddress(province, city, district, address);
            if (!string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(mobile))
            {
                detailAddress += $"({contact},{mobile})";
            }
            return detailAddress;
        }

        /// <summary>
        /// 拼接详细地址字符串（带联系人姓名和电话）
        /// </summary>
        /// <param name="returnAddress"></param>
        /// <returns></returns>
        public static string GetDetailAddressAndMobile(ReturnAddress returnAddress)
        {
            if (returnAddress == null)
            {
                return "";
            }

            return GetDetailAddressAndMobile(returnAddress.Province, returnAddress.City, returnAddress.District, returnAddress.Address, returnAddress.Contact, returnAddress.Mobile);
        }
    }
}
