using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    /// <summary>
    /// 地址库相关
    /// </summary>
    public class RegionService
    {
        #region GetInstance

        private static Lazy<RegionService> _instance = new Lazy<RegionService>(() => new RegionService());
        public static RegionService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        RegionGeneralRepository regionGeneralRep => RepositoryContainer.Resolve<RegionGeneralRepository>();

        #endregion

        /// <summary>
        /// item1 姓名
        /// item2 手机号
        /// item3 省
        /// item4 市
        /// item5 区
        /// item6 详细地址
        /// item7 邮编
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public Tuple<string,string,Region,Region, Region,string,string> ExpressParser(string address)
        {
            address = ExpresssParser.CleanAddress(address);
            var tup = ExpresssParser.FilterPhone(address);
            string phone = tup.Item1;
            address = tup.Item2;
            tup = ExpresssParser.FilterPostalCode(address);
            string postalCode = tup.Item1;
            address = tup.Item2;
            var splitAddress = ExpresssParser.SortAddress(address);
            var delList = new List<string>();
            List<ShoppingMall.Entity.Region> regions = new List<ShoppingMall.Entity.Region>();
            Region province = null;
            Region city = null;
            Region area = null;
            for (int j = 0; j < splitAddress.Count; j++)
            {
                if (province != null && city != null && area != null)
                {
                    break;
                }
                var item = splitAddress[j];
                string delItem = "";
                if (province == null)
                {
                    var tupRegion = GetRegion(item, 1, null, out delItem);
                    province = tupRegion.Item1;
                    if (ExpresssParser.IsDirectlyCity(delItem))
                    {
                        item = ExpresssParser.Regex_Replace($"{delItem}市", item, "");
                        delList.Add(delItem + "市");
                    }
                    if (!string.IsNullOrWhiteSpace(delItem))
                    {
                        item = ExpresssParser.Regex_Replace($"{delItem}", item, "");
                        delList.Add(delItem);
                    }
                }
                if (city == null && !string.IsNullOrWhiteSpace(item))
                {
                    var tupRegion = GetRegion(item, 2, province, out delItem);
                    city = tupRegion.Item1;
                    if (tupRegion.Item2 != null)
                    {
                        province = tupRegion.Item2;
                    }
                    if (!string.IsNullOrWhiteSpace(delItem))
                    {
                        item = ExpresssParser.Regex_Replace($"{delItem}", item, "");
                        delList.Add(delItem);
                    }
                }
                if (area == null && !string.IsNullOrWhiteSpace(item))
                {
                    var tupRegion = GetRegion(item, 3, city, out delItem);
                    area = tupRegion.Item1;
                    if (tupRegion.Item2 != null)
                    {
                        city = tupRegion.Item2;
                    }
                    if (!string.IsNullOrWhiteSpace(delItem))
                    {
                        item = ExpresssParser.Regex_Replace($"{delItem}", item, "");
                        delList.Add(delItem);
                    }
                }
            }
            if ((province == null|| province.ID==0) && city?.ID > 0)
            {
                province = regionGeneralRep.Get(x => x.ID == city.ParentID);
            }
            delList.Add(province?.Name??"");
            delList.Add(city?.Name ?? "");
            delList.Add(area?.Name ?? "");
            delList = delList.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (ExpresssParser.IsDirectlyCity(province?.Name??""))
            {
                delList.Add(province.Name + "市");
            }
            if (delList.Count > 0)
            {
                splitAddress = splitAddress.Except(delList).ToList();
            }
            //需要去掉省市区重复的项
            List<string> _splitAddress = new List<string>();

            foreach (var x in splitAddress)
            {
                string newstr = x;
                foreach (var item in delList)
                {
                    newstr = ExpresssParser.Regex_Replace($"{item}", newstr, "");
                }
                _splitAddress.Add(newstr);
            }
            //按照字段长度排序
            splitAddress = _splitAddress.OrderBy(x => x.Length).ToList();
            string name = ExpresssParser.FilterName(splitAddress);
            if (!string.IsNullOrWhiteSpace(name))
            {
                splitAddress.Remove(name);
            }
            address = string.Join("", splitAddress);
            return new Tuple<string, string, Region, Region, Region, string, string>
                 (name,phone, province, city, area, address, postalCode);
        }

        /// <summary>
        /// 获取省市区数据
        /// </summary>
        /// <param name="item"></param>
        /// <param name="depth"></param>
        /// <param name="parent"></param>
        /// <param name="delItem"></param>
        /// <returns></returns>
        public Tuple<Region, Region> GetRegion(string item, int depth, Region parent, out string delItem)
        {
            Region region = null;
            delItem = "";
            var parentId = parent?.ID ?? 0;
            for (int i = 1; i < item.Length; i++)
            {
                var str = item.Substring(0, i + 1);
                if (!ExpresssParser.IsChinase(str))
                {
                    continue;
                }
                region = regionGeneralRep.Get(x => x.Name == str && x.Depth == depth && (parentId == 0 || x.ParentID == parentId));
                if (region != null)
                {
                    delItem = str;
                    break;
                }
            }
            if (!string.IsNullOrWhiteSpace(delItem))
            {
                item = ExpresssParser.Regex_Replace($"{delItem}", item, "");
            }
            if (region?.ParentID > 0 && (parent?.ID ?? 0) == 0)
            {
                var pRegion = regionGeneralRep.Get(x => x.ID == region.ParentID);
                return new Tuple<Region, Region>(region, pRegion);
            }
            //如果是直辖市,可直接获取直辖市
            if (depth == 2 && region == null && parent != null && parent.ID > 0
                && ExpresssParser.IsDirectlyCity(parent.Name))
            {
                region = regionGeneralRep.Get(x => x.ParentID == parent.ID);
            }
            return new Tuple<Region, Region>(region, null);
        }
    }
}
