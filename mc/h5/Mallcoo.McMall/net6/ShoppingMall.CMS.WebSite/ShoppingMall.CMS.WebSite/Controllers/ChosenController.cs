using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 精选
    /// </summary>
    public class ChosenController : BaseController
    {

        /// <summary>
        /// 商品精选列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryList)]
        // GET: /Chosen/
        public ActionResult ProductChosenCategoryList()
        {

            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { MallID = this.MallID, IncludeGroup = true, PageSize = 999 });
            ViewData["Channels"] = resultChannel.Data.ProductChannels;

            var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true,true));
            ViewData["Shops"] = resultShops.Data;

            return View();
        }

        #region 商品精选

        #region Ztree 相关操作

        #region  加载商品聚合分类Tree

        /// <summary>
        /// 加载商品分类tree
        /// </summary>
        /// <returns></returns>
        public JsonResult GetCategoryTree(long mallID)
        {
            List<TreeData> list = new List<TreeData>();
            Result<List<ProductChosenCategory>> result;
            var api = string.Format(CMSAPIUrlConfig.ProductChosenCategory_Get, mallID);
            result = CMSAPIClient._client.Get<Result<List<ProductChosenCategory>>>(api);
            if (result.Code == CodeEnum.Success)
            {
                var listParent = result.Data.FindAll(x => x.ContentType == ContentType.Item).Where(o => o.ParentID == 0).OrderBy(r => r.Rank).Select(o => new TreeData
                {
                    id = o.ID.ToString(),
                    pareId = o.ParentID,
                    name = "（" + ShoppingMall.CMS.WebSite.Core.Util.ShoppingMall_DataDict.ContentTypeDict[o.ContentType] + "） " + o.Name,
                    open = false,
                    isParent = true,
                    isPcl = o.LinkedID > 0
                }).ToList<TreeData>();

                list.AddRange(listParent);

                var treedata = new TreeData { id = "0", pareId = -1, name = "聚合分类", open = true, isParent = true };
                list.Add(treedata);
                #region 增加商品节点
                Result<List<ProductChosen>> returnRes;
                var reapi = string.Format(CMSAPIUrlConfig.ProductChosen_Get, mallID);
                returnRes = CMSAPIClient._client.Get<Result<List<ProductChosen>>>(reapi);
                if (returnRes.Code == CodeEnum.Success && returnRes.Data != null)
                {
                    foreach (var category in listParent)
                    {
                        var listItem = returnRes.Data.Where(o => o.CategoryID == long.Parse(category.id)).OrderBy(r => r.Rank).Select(o => new TreeData
                        {
                            id = "item" + o.ID.ToString(),
                            pareId = o.CategoryID,
                            name = o.Type == ShoppingMall.Enum.ItemType.Product ? o.Code + " " + o.Name : o.Title,
                            open = false,
                            isPcl = o.LinkedID > 0
                        }).ToList<TreeData>();
                        list.AddRange(listItem);

                    }
                }
                #endregion

            }

            return Json(new APIResult<List<TreeData>>(list));
        }



        #endregion

        #region 分类节点移动(上移、下移)
        /// <summary>
        /// 修改商品精选节点顺序
        /// </summary>
        /// <param name="id1"></param>
        /// <param name="id2"></param>
        /// <returns></returns>
        public JsonResult ChangeCategorySort(long id1, long id2, string type)
        {
            ChangeItemSortModel model = new ChangeItemSortModel
            {
                SourceID = id1,
                TargetID = id2,
                MallID = MallID
            };

            Result<bool> changeResult = CMSAPIClient._client.Post<ChangeItemSortModel, Result<bool>>(CMSAPIUrlConfig.ProductChosenCategory_ChangeSort, model);

            if (changeResult.Code != CodeEnum.Success)
            {
                return Json(new { result = false, msg = changeResult.Message.ToString() });
            }

            return Json(new { result = true, msg = "成功" });
        }
        #endregion

        #region 商品节点移动(上移、下移、拖拽)
        /// <summary>
        /// 修改商品精选的顺序
        /// </summary>
        /// <param name="id1"></param>
        /// <param name="id2"></param>
        /// <returns></returns>
        public JsonResult ChangeItemSort(long id1, long id2)
        {
            ChangeItemSortModel model = new ChangeItemSortModel
            {
                SourceID = id1,
                TargetID = id2,
                MallID=MallID
            };

            Result<bool> changeResult = CMSAPIClient._client.Post<ChangeItemSortModel, Result<bool>>(CMSAPIUrlConfig.ProductChosen_ChangeItemSort, model);

            if (changeResult.Code != CodeEnum.Success)
            {
                return Json(new { result = false, msg = changeResult.Message.ToString() });
            }

            return Json(new { result = true, msg = "成功" });
        }
        #endregion

        #endregion

        #region 商品精选分类新增、编辑
        /// <summary>
        /// 商品精选分类新增、编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        public ActionResult DoChosenCategoryEdit(string postData)
        {
            ProductChosenCategory backCategory = null;
            bool success = false;
            string err = string.Empty;

            var model = JsonConvert.DeserializeObject<ProductChosenCategory>(postData, settings);
            if (model == null)
            {
                return Json(new { success = false, err = "分类编辑失败" });
            }

            if (model.ID < 1)//新增
            {
                Result<ProductChosenCategory> result = CMSAPIClient._client.Post<ProductChosenCategory, Result<ProductChosenCategory>>(CMSAPIUrlConfig.ProductChosenCategory_Post, model);
                if (result.Code == CodeEnum.Success)
                {
                    success = true;
                    backCategory = result.Data;
                }
                else
                {
                    err = result.Message;
                }
            }
            else//编辑
            {
                Result<ProductChosenCategory> result;
                var api = string.Format(CMSAPIUrlConfig.ProductChosenCategory_Get_ID, model.ID) + "&mallId=" + model.MallID;
                result = CMSAPIClient._client.Get<Result<ProductChosenCategory>>(api);
                if (result.Code == CodeEnum.Success)
                {
                    var itemChosenCategory = result.Data;
                    if (itemChosenCategory == null)
                    {
                        err = "未检索到该数据";
                    }
                    else
                    {
                        itemChosenCategory.Name = model.Name;
                        itemChosenCategory.DisplayType = model.DisplayType;
                        itemChosenCategory.IsDisplayOnIndex = model.IsDisplayOnIndex;
                        itemChosenCategory.DisplayOnIndexCount = model.DisplayOnIndexCount;
                        itemChosenCategory.Photo_Decorate = model.Photo_Decorate;

                        Result<bool> returnBool = CMSAPIClient._client.Post<ProductChosenCategory, Result<bool>>(CMSAPIUrlConfig.ProductChosenCategory_Update, itemChosenCategory);
                        if (returnBool.Code == CodeEnum.Success)
                        {
                            success = returnBool.Data;
                            backCategory = itemChosenCategory;
                        }
                        else
                        {
                            err = returnBool.Message;
                        }
                    }
                }
                else
                {
                    err = "未检索到该数据";
                }
            }

            return Json(new { success = success, err = err, backCategory = backCategory });

        }

        #region 商品精选分类显示
        /// <summary>
        /// 商品精选分类显示
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        public JsonResult GetChosenCategory(long id)
        {
            Result<ProductChosenCategory> result;
            var api = string.Format(CMSAPIUrlConfig.ProductChosenCategory_Get_ID, id)+"&mallId="+MallID;
            result = CMSAPIClient._client.Get<Result<ProductChosenCategory>>(api);
            if (result.Code == CodeEnum.Success)
            {
                var model = result.Data;
                if (model == null)
                {
                    return Json(new { msg = "未检索到数据" });
                }
                return Json(new { model = model });
            }
            else
            {
                return Json(new { msg = "未检索到数据" });
            }
        }
        #endregion


        #endregion

        #region 分类下商品显示
        /// <summary>
        /// 分类下商品显示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public JsonResult GetItemChosen(long id)
        {
            var reapi = string.Format(CMSAPIUrlConfig.ProductChosen_Get_ID, id) + "&mallId=" + MallID;
            var returnEntity = CMSAPIClient._client.Get<Result<ProductChosen>>(reapi);
            if (returnEntity.Code == CodeEnum.Success)
            {
                var model = returnEntity.Data;
                var sysfunctionData = "";

                #region 跳转链接配置
                if (returnEntity.Data != null && returnEntity.Data.SysfunctionResID > 0)
                {
                    var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
                    {
                        ResIDList = new List<long>() { returnEntity.Data.SysfunctionResID }
                    });
                    if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
                    {
                        sysfunctionData = Newtonsoft.Json.JsonConvert.SerializeObject(getSysResponse.Data[0]);
                    }
                }
                #endregion

                if (model == null)
                {
                    return Json(new { msg = "未检索到数据" });
                }
                return Json(new { model = model, sysfunctionData = sysfunctionData });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }
        #endregion

        #region 根据选中精选商品，获取其对应的商品实际信息
        public JsonResult GetProductInfoByID(long productID)
        {
            var apiUrl = string.Format(CMSAPIUrlConfig.Product_GetInfoByID, productID, MallID);
            var result = CMSAPIClient._client.Get<Result<ProductInfoByIDDomain>>(apiUrl);

            return Json(new { model = result.Data });
        }
        #endregion

        #region 分类下精选商品编辑
        /// <summary>
        /// 分类下精选商品编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public ActionResult DoItemChosenEdit(ProductChosen postData, Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {

            //postData = ShoppingMall.CMS.WebSite.Util.CommonBLL.ReplaceOnValueToTrue(postData);
            //var model = JsonConvert.DeserializeObject<ProductChosen>(postData, settings);

            postData.SysfunctionResID = UploadSysfunctionRes(sysfunctionRes);

            var result = ItemChosenAddBatchHandle(new List<ProductChosen> { postData });
            return Json(new { success = result.Code == CodeEnum.Success, err = result.Message, backItem = result.Data?[0] });
        }
        #region 上传 跳转链接内容
        /// <summary>
        /// 上传 跳转链接内容
        /// </summary>
        /// <param name="sysfunctionRes">配置的跳转链接内容</param>
        /// <returns>跳转链接内容对应主键</returns>
        private long UploadSysfunctionRes(Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {
            if (sysfunctionRes == null) { return 0; }
            var updateSysRequest = new Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = new List<Mc.Mall.Service.ContractModel.SysfunctionResModel>() { sysfunctionRes } };
            var updateSysResponse = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(updateSysRequest);
            if (updateSysResponse.Code != (int)CodeEnum.Success)
            {
                throw new Exception(string.Format("上传 跳转链接 内容失败，{0}", updateSysResponse.Message));
            }
            return updateSysResponse.Data[0];
        }
        #endregion
        /// <summary>
        /// 批量新增精选商品
        /// </summary>
        /// <param name="postDataList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public ActionResult DoItemChosenBacheAdd(string postDataList)
        {
            List<ProductChosen> chosenList = JsonConvert.DeserializeObject<List<ProductChosen>>(postDataList, settings);

            Result<List<ProductChosen>> result = ItemChosenAddBatchHandle(chosenList);

            return Json(result);
        }

        /// <summary>
        /// 批量新增精选商品
        /// </summary>
        /// <param name="productChosenList">要批量新增的精选商品实体</param>
        /// <returns></returns>
        private Result<List<ProductChosen>> ItemChosenAddBatchHandle(List<ProductChosen> productChosenList, bool isPCL = false)
        {
            Result<List<ProductChosen>> result = new Result<List<ProductChosen>>();

            if (productChosenList == null || productChosenList.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "商品编辑失败";
                return result;
            }

            #region 编辑
            if (productChosenList.Count == 1 && productChosenList[0].ID > 0)
            {
                var updateResult = ItemChosenUpdateHandle(productChosenList[0], isPCL: isPCL);
                result.Code = updateResult.Code;
                result.Message = updateResult.Message;
                result.Data = new List<ProductChosen> { updateResult.Data };
                return result;
            }
            #endregion

            var returnAddBool = CMSAPIClient._client.Post<List<ProductChosen>, Result<Dictionary<long, bool>>>(isPCL ? CMSAPIUrlConfig.PCL_ProductChosen_AddBatch : CMSAPIUrlConfig.ProductChosen_AddBatch, productChosenList);
            if (returnAddBool.Code != CodeEnum.Success)
            {
                result.Code = returnAddBool.Code;
                result.Message = returnAddBool.Message;
                return result;
            }

            #region 拼接结果集
            result.Data = new List<ProductChosen>();
            foreach (var productChosen in productChosenList)
            {
                var addResult = returnAddBool.Data[productChosen.ItemID];

                if (addResult)
                {
                    result.Message += string.Format("“{0}”保存成功 <br />", productChosen.Name);
                    result.Data.Add(productChosen);
                }
                else
                {
                    result.Message += string.Format("“{0}”保存失败 <br />", productChosen.Name);
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 单条编辑
        /// </summary>
        /// <param name="model">要编辑的精选商品实体</param>
        /// <returns></returns>
        private Result<ProductChosen> ItemChosenUpdateHandle(ProductChosen model, bool isPCL = false)
        {
            Result<ProductChosen> result = new Result<ProductChosen>();

            var idUrl = string.Format(isPCL ? CMSAPIUrlConfig.PCL_ProductChosen_Get_ID : CMSAPIUrlConfig.ProductChosen_Get_ID, model.ID) + "&mallId=" + model.MallID;
            var returnEntity = CMSAPIClient._client.Get<Result<ProductChosen>>(idUrl);
            if (returnEntity.Code != CodeEnum.Success || returnEntity.Data == null)
            {
                result.Code = returnEntity.Code;
                result.Message = "未检索到该数据";
                return result;
            }

            var itemChosen = returnEntity.Data;

            itemChosen.ItemID = model.ItemID;

            itemChosen.Code = model.Code;
            itemChosen.Title = model.Title;
            //itemChosen.ModelTitle = model.ModelTitle;
            itemChosen.Name = model.Name;
            //商城价是不可编辑项目，仅在新增时保存，不允许修改
            itemChosen.MarketPrice = model.MarketPrice;
            itemChosen.Price = model.Price;
            itemChosen.Point = model.Point;
            itemChosen.Photo = model.Photo;

            itemChosen.IsDisplayOnIndex = model.IsDisplayOnIndex;
            //itemChosen.IsFollowProduct = model.IsFollowProduct;
            itemChosen.SysfunctionResID = model.SysfunctionResID;

            //执行更新
            var returnUpdateBool = CMSAPIClient._client.Post<ProductChosen, Result<bool>>(isPCL ? CMSAPIUrlConfig.PCL_ProductChosen_Update : CMSAPIUrlConfig.ProductChosen_Update, itemChosen);
            if (returnUpdateBool.Code != CodeEnum.Success)
            {
                result.Code = returnUpdateBool.Code;
                result.Message = returnUpdateBool.Message;
                return result;
            }

            result.Data = itemChosen;
            return result;
        }

        #endregion

        #region 分类删除
        /// <summary>
        /// 分类删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        public JsonResult DeleteCategory(long id)
        {

            var dic = new Dictionary<string, string>();
            dic.Add("id", id.ToString());
            dic.Add("mallId", MallID.ToString());

            //result = CMSAPIClient._client.Post<ProductChosenCategory, Result<ProductChosenCategory>>(CMSAPIUrlConfig.ProductChosenCategory_Post, model);

            Result<bool> delRturn = CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.ProductChosenCategory_Del, new Dictionary<string, string>(), dic);
            if (delRturn.Code == CodeEnum.Success)
            {
                return Json(new { result = true, msg = "删除成功" });
            }
            else
            {
                return Json(new { result = false, msg = "删除失败" });
            }

        }
        #endregion

        #region 商品列表
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="keyword">模糊条件</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public ActionResult ProductListView(ProductChosenSearch search)
        {
            var retList = CMSAPIClient._client.Post<ProductChosenSearch, Result<ProductDomain>>(CMSAPIUrlConfig.Product_ChosenSearch, search);
            if (retList.Code == CodeEnum.Success)
            {
                long count = 0;
                var productList = retList.Data.Products;
                count = retList.Data.ProductCount;
                var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)count, search.jsFunc + "({0})");

                ViewBag.ShopList = retList.Data.Shops;
                ViewBag.photoList = retList.Data.PhotoUrls;
                ViewBag.itemList = productList;
                ViewBag.ProductSpecList = retList.Data.ProductSaleDescs;
                ViewBag.ProductSpecExpensesList = retList.Data.ProductSpecExpenses;
                ViewBag.pager = pager;
                ViewBag.ChannelList = retList.Data.ProductChannelMapList;
                ViewBag.DeliveryChannels = retList.Data.ProductDeliveryChannels;
            }
            return View();
        }

        #region 删除商品精选
        /// <summary>
        /// 删除首页精选商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        public JsonResult DeleteItem(long id)
        {
            var dic = new Dictionary<string, string>();
            dic.Add("id", id.ToString());
            dic.Add("mallID", MallID.ToString());
            Result<bool> delRturn = CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.ProductChosen_Del_ID, new Dictionary<string, string>(), dic);

            return Json(new { success = delRturn.Code == CodeEnum.Success, msg = delRturn.Message });
        }


        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        public JsonResult DeleteBatch(ChoseDeleteBatchRequest request)
        {
            Result result = new Result();
            if (request.MallID == 0 || request.ItemIds == null)
            {
                result.SetError("参数错误");
                return Json(result);
            }
            else if (request.ItemIds.Count == 0)
            {
                result.SetError("请选择需要删除的商品");
                return Json(result);
            }
            result = CMSAPIClient._client.Post<ChoseDeleteBatchRequest, Result>(CMSAPIUrlConfig.ProductChosen_Del_Batch, request);
            return Json(result);
        }
        #endregion

        #endregion

        #endregion
        /// <summary>
        /// 分类精选列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenList, PermissionType.PCL_CustomerCategoryChosenList)]
        public ActionResult CustomerCategoryChosenList(long mallID)
        {
            #region 分类精选选择列表
            //商品分类列表
            var search = new CustomerCategorySearch() { MallID = this.MallID, IsParent = false, PageSize = 10000, PageIndex = 1, Status = Status.Normal };
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_SearchList, search);
            if (result.Code == CodeEnum.Success) { ViewBag.CategorySelList = result.Data.CustomerCategorys; }

            //精选分类列表
            var customerUrl = string.Format(CMSAPIUrlConfig.CustomerCategoryChosen_Get, mallID);
            Result<List<CustomerCategoryChosen>> customerChosenResult = CMSAPIClient._client.Get<Result<List<CustomerCategoryChosen>>>(customerUrl);
            if (customerChosenResult.Code == CodeEnum.Success) { ViewBag.CustomerCategoryChosenList = customerChosenResult.Data; }
            #endregion

            return View();
        }

        #region 分类精选


        /// <summary>
        /// 分类精选保存
        /// </summary>
        /// <param name="chosenCategory">要添加的精选分类</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        public JsonResult CategoryAdd(CustomerCategory chosenCategory)
        {
            var returnFlag = CMSAPIClient._client.Post<CustomerCategory, Result<bool>>(CMSAPIUrlConfig.CustomerCategoryChosen_Post, chosenCategory);

            return Json(new APIResult { Code = returnFlag.Code, Message = returnFlag.Message });
        }

        /// <summary>
        /// 分类精选删除
        /// </summary>
        /// <param name="chosenCategory">要删除的精选分类</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        public JsonResult CategoryUpdate(List<CustomerCategory> chosenCategoryList)
        {
            var returnFlag = CMSAPIClient._client.Post<List<CustomerCategory>, Result<bool>>(CMSAPIUrlConfig.CustomerCategoryChosen_Update, chosenCategoryList);

            return Json(new APIResult { Code = returnFlag.Code, Message = returnFlag.Message });
        }

        #endregion


        #region 精选分类列表相关

        /// <summary>
        /// 精选分类列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenList)]
        public ActionResult ChosenList()
        {
            //获取所有正常的商品一级分类列表
            var search = new CustomerCategorySearch() { MallID = this.MallID, IsParent = true, PageSize = 10000, PageIndex = 1, Status = Status.Normal };
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search);
            if (result.Code == CodeEnum.Success) { ViewBag.CategorySelList = result.Data.CustomerCategorys; }

            return View();
        }
        /// <summary>
        /// 精选分类列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenList)]
        public ActionResult ChosenListView(CustomerCategorySearch search)
        {
            //获取指定查询条件下的精选的商品分类
            search.Status = Status.Normal;
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_SearchList, search);

            return View(result.Data);
        }
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        public ActionResult ChosenAddView(CustomerCategorySearch search)
        {
            search.Status = Status.Normal;
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_SearchList, search);

            return View(result.Data);
        }
        #endregion


        #region 公共商品库
        /// <summary>
        /// 商品精选列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductChosenCategoryList)]
        // GET: /Chosen/
        public ActionResult ProductChosenCategoryListPCL()
        {

            var resultChannel = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_PCL_ChannelList, new ProductChannelSearch() { PageSize = 999 });
            ViewData["Channels"] = resultChannel.Data.ProductChannels;

            var resultShops = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(string.Format(CMSAPIUrlConfig.PCL_MallProduct_GetShops, this.MallID, true));
            ViewData["Shops"] = resultShops.Data;

            return View("ProductChosenCategoryList");
        }


        /// <summary>
        /// 加载商品分类tree
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductChosenCategoryList)]
        public JsonResult GetCategoryTreePCL(long mallID)
        {
            List<TreeData> list = new List<TreeData>();
            Result<List<ProductChosenCategory>> result;
            var api = string.Format(CMSAPIUrlConfig.PCL_ProductChosenCategory_Get, mallID);
            result = CMSAPIClient._client.Get<Result<List<ProductChosenCategory>>>(api);
            if (result.Code == CodeEnum.Success)
            {
                var listParent = result.Data.FindAll(x => x.ContentType == ContentType.Item).Where(o => o.ParentID == 0).OrderBy(r => r.Rank).Select(o => new TreeData
                {
                    id = o.ID.ToString(),
                    pareId = o.ParentID,
                    name = "（" + ShoppingMall.CMS.WebSite.Core.Util.ShoppingMall_DataDict.ContentTypeDict[o.ContentType] + "） " + o.Name,
                    open = false,
                    isParent = true,
                    isPcl = o.LinkedID > 0
                }).ToList<TreeData>();

                list.AddRange(listParent);

                var treedata = new TreeData { id = "0", pareId = -1, name = "聚合分类", open = true, isParent = true };
                list.Add(treedata);
                #region 增加商品节点
                Result<List<ProductChosen>> returnRes;
                var reapi = string.Format(CMSAPIUrlConfig.PCL_ProductChosen_Get, mallID);
                returnRes = CMSAPIClient._client.Get<Result<List<ProductChosen>>>(reapi);
                if (returnRes.Code == CodeEnum.Success && returnRes.Data != null)
                {
                    foreach (var category in listParent)
                    {
                        var listItem = returnRes.Data.Where(o => o.CategoryID == long.Parse(category.id)).OrderBy(r => r.Rank).Select(o => new TreeData
                        {
                            id = "item" + o.ID.ToString(),
                            pareId = o.CategoryID,
                            name = o.Type == ShoppingMall.Enum.ItemType.Product ? o.Code + " " + o.Name : o.Title,
                            open = false,
                            isPcl = o.LinkedID > 0
                        }).ToList<TreeData>();
                        list.AddRange(listItem);

                    }
                }
                #endregion

            }

            return Json(new APIResult<List<TreeData>>(list));
        }

        /// <summary>
        /// 商品精选分类显示
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenEdit)]
        public JsonResult GetChosenCategoryPCL(long id)
        {
            Result<ProductChosenCategory> result;
            var api = string.Format(CMSAPIUrlConfig.PCL_ProductChosenCategory_Get_ID, id);
            result = CMSAPIClient._client.Get<Result<ProductChosenCategory>>(api);
            if (result.Code == CodeEnum.Success)
            {
                var model = result.Data;
                if (model == null)
                {
                    return Json(new { msg = "未检索到数据" });
                }
                return Json(new { model = model });
            }
            else
            {
                return Json(new { msg = "未检索到数据" });
            }
        }

        /// <summary>
        /// 修改商品精选节点顺序
        /// </summary>
        /// <param name="id1"></param>
        /// <param name="id2"></param>
        /// <returns></returns>
        public JsonResult ChangeCategorySortPCL(long id1, long id2, string type)
        {
            ChangeItemSortModel model = new ChangeItemSortModel
            {
                SourceID = id1,
                TargetID = id2,
                MallID = MallID
            };

            Result<bool> changeResult = CMSAPIClient._client.Post<ChangeItemSortModel, Result<bool>>(CMSAPIUrlConfig.PCL_ProductChosenCategory_ChangeSort, model);

            if (changeResult.Code != CodeEnum.Success)
            {
                return Json(new { result = false, msg = changeResult.Message.ToString() });
            }

            return Json(new { result = true, msg = "成功" });
        }

        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="keyword">模糊条件</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult ProductListViewPCL(ProductChosenSearch search)
        {
            var retList = CMSAPIClient._client.Post<ProductChosenSearch, Result<ProductDomain>>(CMSAPIUrlConfig.PCL_Product_ChosenSearch, search);
            if (retList.Code == CodeEnum.Success)
            {
                long count = 0;
                var productList = retList.Data.Products;
                count = retList.Data.ProductCount;
                var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)count, search.jsFunc + "({0})");

                ViewBag.ShopList = retList.Data.Shops;
                ViewBag.photoList = retList.Data.PhotoUrls;
                ViewBag.itemList = productList;
                ViewBag.ProductSpecList = retList.Data.ProductSaleDescs;
                ViewBag.ProductSpecExpensesList = retList.Data.ProductSpecExpenses;
                ViewBag.pager = pager;
                ViewBag.ChannelList = retList.Data.ProductChannelMapList;
                ViewBag.DeliveryChannels = retList.Data.ProductDeliveryChannels;
            }
            return View("ProductListView");
        }


        /// <summary>
        /// 批量新增精选商品
        /// </summary>
        /// <param name="postDataList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductChosenCategoryEdit)]
        public ActionResult DoItemChosenBachePCLAdd(string postDataList)
        {
            List<ProductChosen> chosenList = JsonConvert.DeserializeObject<List<ProductChosen>>(postDataList, settings);

            Result<List<ProductChosen>> result = ItemChosenAddBatchHandle(chosenList, isPCL: true);

            return Json(result);
        }

        /// <summary>
        /// 分类下商品显示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public JsonResult GetItemChosenPCL(long id)
        {
            var reapi = string.Format(CMSAPIUrlConfig.PCL_ProductChosen_Get_ID, id);
            var returnEntity = CMSAPIClient._client.Get<Result<ProductChosen>>(reapi);
            if (returnEntity.Code == CodeEnum.Success)
            {
                var model = returnEntity.Data;
                var sysfunctionData = "";

                #region 跳转链接配置
                if (returnEntity.Data != null && returnEntity.Data.SysfunctionResID > 0)
                {
                    var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
                    {
                        ResIDList = new List<long>() { returnEntity.Data.SysfunctionResID }
                    });
                    if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
                    {
                        sysfunctionData = Newtonsoft.Json.JsonConvert.SerializeObject(getSysResponse.Data[0]);
                    }
                }
                #endregion

                if (model == null)
                {
                    return Json(new { msg = "未检索到数据" });
                }
                return Json(new { model = model, sysfunctionData = sysfunctionData });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }


        /// <summary>
        /// 商品精选分类新增、编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenEdit)]
        public ActionResult DoChosenCategoryPCLEdit(string postData)
        {
            ProductChosenCategory backCategory = null;
            bool success = false;
            string err = string.Empty;

            var model = JsonConvert.DeserializeObject<ProductChosenCategory>(postData, settings);
            if (model == null)
            {
                return Json(new { success = false, err = "分类编辑失败" });
            }

            if (model.ID < 1)//新增
            {
                Result<ProductChosenCategory> result = CMSAPIClient._client.Post<ProductChosenCategory, Result<ProductChosenCategory>>(CMSAPIUrlConfig.PCL_ProductChosenCategory_Post, model);
                if (result.Code == CodeEnum.Success)
                {
                    success = true;
                    backCategory = result.Data;
                }
                else
                {
                    err = result.Message;
                }
            }
            else//编辑
            {
                Result<ProductChosenCategory> result;
                var api = string.Format(CMSAPIUrlConfig.PCL_ProductChosenCategory_Get_ID, model.ID);
                result = CMSAPIClient._client.Get<Result<ProductChosenCategory>>(api);
                if (result.Code == CodeEnum.Success)
                {
                    var itemChosenCategory = result.Data;
                    if (itemChosenCategory == null)
                    {
                        err = "未检索到该数据";
                    }
                    else
                    {
                        itemChosenCategory.Name = model.Name;
                        itemChosenCategory.DisplayType = model.DisplayType;
                        itemChosenCategory.IsDisplayOnIndex = model.IsDisplayOnIndex;
                        itemChosenCategory.DisplayOnIndexCount = model.DisplayOnIndexCount;
                        itemChosenCategory.Photo_Decorate = model.Photo_Decorate;

                        Result<bool> returnBool = CMSAPIClient._client.Post<ProductChosenCategory, Result<bool>>(CMSAPIUrlConfig.PCL_ProductChosenCategory_Update, itemChosenCategory);
                        if (returnBool.Code == CodeEnum.Success)
                        {
                            success = returnBool.Data;
                            backCategory = itemChosenCategory;
                        }
                        else
                        {
                            err = returnBool.Message;
                        }
                    }
                }
                else
                {
                    err = "未检索到该数据";
                }
            }

            return Json(new { success = success, err = err, backCategory = backCategory });

        }

        /// <summary>
        /// 分类下精选商品编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductChosenCategoryEdit)]
        public ActionResult DoItemChosenPCLEdit(ProductChosen postData, Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {

            //postData = ShoppingMall.CMS.WebSite.Util.CommonBLL.ReplaceOnValueToTrue(postData);
            //var model = JsonConvert.DeserializeObject<ProductChosen>(postData, settings);

            postData.SysfunctionResID = UploadSysfunctionRes(sysfunctionRes);

            var result = ItemChosenAddBatchHandle(new List<ProductChosen> { postData }, isPCL: true);
            return Json(new { success = result.Code == CodeEnum.Success, err = result.Message, backItem = result.Data?[0] });
        }

        /// <summary>
        /// 删除首页精选商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public JsonResult DeleteItemPCL(long id)
        {
            var dic = new Dictionary<string, string>();
            dic.Add("id", id.ToString());
            Result<bool> delRturn = CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.PCL_ProductChosen_Del_ID, new Dictionary<string, string>(), dic);

            return Json(new { success = delRturn.Code == CodeEnum.Success, msg = delRturn.Message });
        }


        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public JsonResult DeleteBatchPCL(ChoseDeleteBatchRequest request)
        {
            Result result = new Result();
            if (request.MallID == 0 || request.ItemIds == null)
            {
                result.SetError("参数错误");
                return Json(result);
            }
            else if (request.ItemIds.Count == 0)
            {
                result.SetError("请选择需要删除的商品");
                return Json(result);
            }
            result = CMSAPIClient._client.Post<ChoseDeleteBatchRequest, Result>(CMSAPIUrlConfig.PCL_ProductChosen_Del_Batch, request);
            return Json(result);
        }

        /// <summary>
        /// 分类删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductChosenCategoryDelete)]
        public JsonResult DeleteCategoryPCL(long id)
        {

            var dic = new Dictionary<string, string>();
            dic.Add("id", id.ToString());
            dic.Add("mallId", MallID.ToString());

            Result<bool> delRturn = CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.PCL_ProductChosenCategory_Del, new Dictionary<string, string>(), dic);
            if (delRturn.Code == CodeEnum.Success)
            {
                return Json(new { result = true, msg = "删除成功" });
            }
            else
            {
                return Json(new { result = false, msg = "删除失败" });
            }

        }


        /// <summary>
        /// 精选分类列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenList)]
        public ActionResult ChosenListPCL()
        {
            //获取所有正常的商品一级分类列表
            var search = new CustomerCategorySearch() { MallID = this.MallID, IsParent = true, PageSize = 10000, PageIndex = 1, Status = Status.Normal };
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.PCL_CustomerCategory_Search, search);
            if (result.Code == CodeEnum.Success) { ViewBag.CategorySelList = result.Data.CustomerCategorys; }

            return View("ChosenList");
        }


        /// <summary>
        /// 精选分类列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenList)]
        public ActionResult ChosenListViewPCL(CustomerCategorySearch search)
        {
            //获取指定查询条件下的精选的商品分类
            search.Status = Status.Normal;
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.PCL_CustomerCategory_SearchList, search);

            return View("ChosenListView", result.Data);
        }

        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenEdit)]
        public ActionResult ChosenAddViewPCL(CustomerCategorySearch search)
        {
            search.Status = Status.Normal;
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.PCL_CustomerCategory_SearchList, search);

            return View("ChosenAddView", result.Data);
        }
        /// <summary>
        /// 分类精选保存
        /// </summary>
        /// <param name="chosenCategory">要添加的精选分类</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenEdit)]
        public JsonResult CategoryPCLAdd(CustomerCategory chosenCategory)
        {
            var returnFlag = CMSAPIClient._client.Post<CustomerCategory, Result<bool>>(CMSAPIUrlConfig.PCL_CustomerCategoryChosen_Post, chosenCategory);

            return Json(new APIResult { Code = returnFlag.Code, Message = returnFlag.Message });
        }

        /// <summary>
        /// 分类精选删除
        /// </summary>
        /// <param name="chosenCategory">要删除的精选分类</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryChosenEdit)]
        public JsonResult CategoryPCLUpdate(List<CustomerCategory> chosenCategoryList)
        {
            var returnFlag = CMSAPIClient._client.Post<List<CustomerCategory>, Result<bool>>(CMSAPIUrlConfig.PCL_CustomerCategoryChosen_Update, chosenCategoryList);

            return Json(new APIResult { Code = returnFlag.Code, Message = returnFlag.Message });
        }
        #endregion
    }
}