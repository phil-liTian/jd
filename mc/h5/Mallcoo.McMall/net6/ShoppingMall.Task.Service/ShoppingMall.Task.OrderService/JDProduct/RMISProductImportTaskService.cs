using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Enum;

namespace ShoppingMall.Task.OrderService
{
    public partial class JDProductImportTaskService
    {
        #region 仓储初始化
        private RMISSyncTaskRepository RMISSyncTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<RMISSyncTaskRepository>();
            }
        }

        private ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        #endregion

        #region 昂捷商品导入
        public void RMISImportRun(JDProductImportTask findOneImportTask)
        {
            var productIDs = new List<long>();//导入成功的商品ID
            var failedSkuList = new List<FailedSku>();

            try
            {
                JDProductImportTaskRep.ClearSpecfiedFailedSkuList(findOneImportTask.ID);

                #region 导入昂捷商品到商场商户

                if (findOneImportTask.isAllImport)
                {
                    #region 全部导入
                    var perCount = 0;
                    int pageNo = 1;
                    do
                    {
                        #region 获取该商品组下sku集合，每批次获取50条sku

                        GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
                        {
                            IsNotPage = false,
                            CurrentPage = pageNo,
                            PageSize = 50,
                            Tag = new ThirdParty.Service.Model.RMIS.Tag()
                        };

                        var getPrdBaseInfoRes = RMIS_ProductService.GetInstance.GetPrdBaseInfo(findOneImportTask.MallID, request);

                        #endregion

                        if (getPrdBaseInfoRes.IsSuccess)
                        {
                            var skuList = getPrdBaseInfoRes.ObjectData.ReturnObject;

                            perCount = skuList.Count();

                            var toImportSkuList = skuList.Where(x => !findOneImportTask.skuIDList.Contains(x.c_gcode)).ToList();
                            var toImportSkuIDList = toImportSkuList.Select(x => x.c_gcode).Distinct().ToList();

                            foreach (var skuInfo in skuList)
                            {
                                var result = ImportSku_RMIS(skuInfo, findOneImportTask);

                                productIDs.Add(result.Item1);
                                UpdateFailedSkuList(failedSkuList, skuInfo.c_gcode, !result.Item2, result.Item3);
                            }

                        }
                        else
                        {
                            UpdateFailedSkuList(failedSkuList, "", true, string.Format("获取商品数据失败：{0}", getPrdBaseInfoRes.Message));
                        }

                        pageNo += 1;

                    } while (perCount == 50);

                    #endregion
                }
                else
                {
                    #region 按选中的sku导入

                    GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
                    {
                        IsNotPage = true,
                        CurrentPage = 1,
                        PageSize = findOneImportTask.skuIDList.Count,
                        Tag = new ThirdParty.Service.Model.RMIS.Tag()
                        {
                            GdsCode = string.Join(",", findOneImportTask.skuIDList)
                        }
                    };

                    var getPrdBaseInfoRes = RMIS_ProductService.GetInstance.GetPrdBaseInfo(findOneImportTask.MallID, request);

                    if (getPrdBaseInfoRes.IsSuccess)
                    {
                        var skuList = getPrdBaseInfoRes.ObjectData.ReturnObject;

                        foreach (var skuInfo in skuList)
                        {
                            var result = ImportSku_RMIS(skuInfo, findOneImportTask);

                            if (result.Item1 > 0)
                            {
                                productIDs.Add(result.Item1);
                            }

                            UpdateFailedSkuList(failedSkuList, skuInfo.c_gcode, !result.Item2, result.Item3);
                        }
                    }
                    else
                    {
                        UpdateFailedSkuList(failedSkuList, "", true, string.Format("获取商品数据失败：{0}", getPrdBaseInfoRes.Message));
                    }


                    #endregion
                }

                #endregion

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"RMISImportRun出错：{ex.Message}");
                UpdateFailedSkuList(failedSkuList, "", true, ex.Message.ToString());
            }

            finally
            {
                JDProductImportTaskRep.SetImportStatus(findOneImportTask.ID, failedSkuList);
            }

            #region 按揭商品同步任务表

            if (productIDs.Count > 0)
            {
                List<RMISSyncTask> RMISSyncTasks = new List<RMISSyncTask>();
                foreach (var productId in productIDs)
                {
                    RMISSyncTasks.Add(new RMISSyncTask()
                    {
                        MallID = findOneImportTask.MallID,
                        ProductID = productId
                    });
                }

                RMISSyncTaskRep.InsertBatch(RMISSyncTasks);
            }

            #endregion
        }

        /// <summary>
        /// 导入昂捷商品
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <param name="importTask"></param>
        /// <returns>商品ID, 是否成功，错误原因</returns>
        private Tuple<long, bool, string> ImportSku_RMIS(GetPrdBaseInfo_Model skuInfo, JDProductImportTask importTask)
        {
            string tracId = Guid.NewGuid().ToString("n");
            int propertyIndex = 1;
            //商品图片，默认图片
            var skuImg = "mc/64/wb/cc/79-6362-415f-9d6a-1b47c15e1138.png";

            //经商榷 c_depth 代替 商品的Code， c_depth 是decimal类型需要去小数
            string productCode = Convert.ToInt32(skuInfo.c_depth).ToString();
            using (EFContext context = new EFContext())
            {
                bool productSpecExist = context.ProductSpecDB.FirstOrDefault(x => x.MallID == importTask.MallID && x.Code == skuInfo.c_gcode && x.ProductSource3TP == ProductSource3TP.RMIS && x.Status == Status.Normal) != null;
                if (productSpecExist)
                {
                    //Loger.GetInstance.LogInfo($"ImportSku_RMIS:当前商户已存在商品Sku编码-skuInfo:{JsonConvert.SerializeObject(skuInfo)}-importTask:{JsonConvert.SerializeObject(importTask)}", tracId);
                    return new Tuple<long, bool, string>(0, false, "所选商户下已包含商品编码为" + skuInfo.c_gcode + "的商品");
                }
                Product product = null;
                //若productCode为0 直接创建商品
                if (!productCode.Equals("0"))
                {
                    product = context.ProductDB.AsNoTracking().Where(x => x.MallID == importTask.MallID && x.ShopID == importTask.ShopID && x.Code == productCode && x.ProductSource3TP == ProductSource3TP.RMIS && x.Status == Status.Normal).FirstOrDefault();
                }
                //判断商品是否存在
                bool productExist = true;
                //1、没有找到商品新增商品
                if (product == null)
                {
                    productExist = false;
                    //添加新的商品 
                    product = AddNewProduct(context,productCode, importTask, skuInfo);

                    //保存商品拓展信息
                    AddProductExpand(product, skuInfo);
                }

                //2、添加属性
                ProductProperty productProperty = null;
                if (!productExist)
                {
                    productProperty = AddProductProperty(context,importTask, product, "规格");
                }
                else
                {
                    productProperty = context.ProductPropertyDB.FirstOrDefault(x => x.ProductID == product.ID);
                }
                if (productExist)
                {
                    propertyIndex = context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).Select(x => x.ID).Count() + 1;
                }
                string propertyName = string.IsNullOrWhiteSpace(skuInfo.c_model) ? $"规格{propertyIndex}" : skuInfo.c_model;
                //3、添加属性值
                ProductPropertyValue productPropertyValue = AddProductPropertyValue(context,importTask, productProperty, product.ID, skuImg, propertyName);

                //4、添加规格
                ProductSpec productSpec = AddProductSpec(context,importTask, product, skuInfo, productProperty, productPropertyValue, !productExist);

                //5、添加规格价格
                ProductSpecExpenses productSpecExpenses = AddProductSpecExpenses(context,importTask, skuInfo, product, productSpec);

                //6、添加 商品描述 （商品不存在时添加）
                if (!productExist)
                {
                    AddProductDesc(context,importTask, product);
                }
                long channelId = 0;
                if (!productExist)
                {
                    channelId = context.ProductChannelDB.FirstOrDefault(x => x.MallID == product.MallID && x.SourceType == product.ProductSource3TP)?.ID ?? 0;
                    product.ChannelID = channelId;
                }
                product.StoreCount += productSpec.StoreCount;
                //7、Mysql product库存数据保存
                context.SaveChanges();

                //8、添加商品分组（商品不存在时添加——mongodb 数据）
                if (!productExist)
                {
                    AddProductCategory(context,product, importTask);
                }

                //9、添加 商品sku图片（若有图片更新规格图片）
                string uploadImg = UploadProductSkuImg(skuInfo);
                if (!string.IsNullOrEmpty(uploadImg))
                {
                    productPropertyValue.ImgUrl = uploadImg;
                    context.SaveChanges();
                }

                AddProductImg(product.ID, productPropertyValue.ImgUrl, uploadImg);

                return new Tuple<long, bool, string>(product.ID, true, "");

            }
        }

        /// <summary>
        /// 保存商品拓展信息
        /// </summary>
        /// <param name="product"></param>
        /// <param name="skuInfo"></param>
        private void AddProductExpand(Product product, GetPrdBaseInfo_Model skuInfo)
        {
            productExpandRep.Insert(new ProductExpand
            {
                MallId = product.MallID,
                ShopId = product.ShopID,
                ProductId = product.ID,
                OpenedPreSaleCount = false,
                PreSaleCount = 0,
                Tax = Convert.ToDecimal(skuInfo.c_tax_rate),
                TaxCategoryCode = skuInfo.c_gds_tax_code,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Creator = product.Creator,
                CreatorID = product.CreatorID,
                Updator = product.Updator,
                UpdatorID = product.UpdatorID
            });
        }

        /// <summary>
        /// 添加商品图片
        /// </summary>
        /// <param name="id"></param>
        /// <param name="imgUrl"></param>
        /// <param name="uploadImg"></param>
        private void AddProductImg(long id, string imgUrl, string uploadImg)
        {
            var photpRepoList = PhotoRepo.GetList(x => x.RID == id && x.Type == Enum.PhotoType.ProductPhoto);
            var maxRank = photpRepoList != null && photpRepoList.Count > 0 ? photpRepoList.Max(x => x.Rank) : 1;
            // 若uploadImg 表示为默认图片 默认图片不需要重复添加
            if ((string.IsNullOrEmpty(uploadImg) && photpRepoList.Count == 0) || (!string.IsNullOrEmpty(uploadImg) && photpRepoList.Count < 5))//最多五张图
            {
                PhotoRepo.Insert(new Photo()
                {
                    IsDefault = true,
                    Rank = maxRank + 1,
                    Type = Enum.PhotoType.ProductPhoto,
                    Url = imgUrl,
                    RID = id
                });
            }
        }

        /// <summary>
        /// 上传商品规格图片
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <returns></returns>
        private string UploadProductSkuImg(GetPrdBaseInfo_Model skuInfo)
        {
            string skuImg = "";
            if (skuInfo.c_picture != null && string.IsNullOrEmpty(skuInfo.c_picture) == false)
            {
                UploadImgResquest uploadImgResquest = new UploadImgResquest()
                {
                    pid = skuInfo.c_picture,
                    folder = "mc",
                    type = 2,
                };

                var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(uploadImgResquest);

                if (uploadImgResponse.err == null)
                {
                    skuImg = "mc/" + uploadImgResponse.filePath;
                }
            }

            return skuImg;

        }

        /// <summary>
        /// 添加商品描述
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="product"></param>
        private void AddProductDesc(EFContext context, JDProductImportTask importTask, Product product)
        {
            context.ProductDescDB.Add(new ProductDesc()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                Desc = "暂无简介",
                ProductID = product.ID,
            });
            context.SaveChanges();
        }

        //添加商品分组
        private void AddProductCategory(EFContext context, Product product, JDProductImportTask importTask)
        {
            ProductCategoryMapRep.Insert(new ProductCategoryMap()
            {
                ProductID = product.ID,
                MallID = product.MallID,
                ProductSource = product.ProductSource,
                IsDisplayOnList = true,
                CustomerCategoryIDList = importTask.ProductCategoryMapList
            });
        }

        /// <summary>
        /// 添加规格值
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="skuInfo"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <returns></returns>
        private ProductSpecExpenses AddProductSpecExpenses(EFContext context, JDProductImportTask importTask, GetPrdBaseInfo_Model skuInfo, Product product, ProductSpec productSpec)
        {
            var productSpecExpenses = new ProductSpecExpenses()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ExpensesType = Enum.ExpensesType.Cash,
                CostPrice = Convert.ToDecimal(skuInfo.c_price),
                //MarketPrice = marketPrice,不设置，支持编辑
                SumPrice = Convert.ToDecimal(skuInfo.c_price),
                Price = Convert.ToDecimal(skuInfo.c_price),
                Points = 0,
                ProductSpecID = productSpec.ID,
            };

            context.ProductSpecExpensesDB.Add(productSpecExpenses);
            context.SaveChanges();
            return productSpecExpenses;
        }

        /// <summary>
        /// 添加商品规格
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="product"></param>
        /// <param name="skuInfo"></param>
        /// <param name="productProperty"></param>
        /// <param name="productPropertyValue"></param>
        /// <param name="isDefault"></param>
        /// <returns></returns>
        private ProductSpec AddProductSpec(EFContext context, JDProductImportTask importTask, Product product, GetPrdBaseInfo_Model skuInfo, ProductProperty productProperty, ProductPropertyValue productPropertyValue, bool isDefault = false)
        {
            var productSpec = new ProductSpec()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ShopID = product.ShopID,
                Code = skuInfo.c_gcode.ToString(),
                ProductSource3TP = ProductSource3TP.RMIS,
                SkuGroupCode = importTask.SkuGroupCode,
                SaleCount = 0,
                IsDefault = isDefault,
                IsSale = true,
                PropertyIds = string.Join(",", productProperty.ID),
                PropertyNames = string.Join(",", productProperty.Name),
                PropertyValueNames = string.Join(",", productPropertyValue.Name),
                PropertyValueIds = string.Join(",", productPropertyValue.ID),
                StoreCount = 50,
            };
            context.ProductSpecDB.Add(productSpec);
            context.SaveChanges();
            return productSpec;
        }

        /// <summary>
        /// 添加属性值
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="productProperty"></param>
        /// <param name="productId"></param>
        /// <param name="skuImg"></param>
        /// <param name="pValueName"></param>
        /// <returns></returns>
        private ProductPropertyValue AddProductPropertyValue(EFContext context, JDProductImportTask importTask, ProductProperty productProperty, long productId, string skuImg, string pValueName)
        {
            ProductPropertyValue ProductPropertyValue = new ProductPropertyValue()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                Name = pValueName,
                ProductPropertyID = productProperty.ID,
                ProductPropertyName = productProperty.Name,
                ImgUrl = skuImg,
                ProductID = productId,
                IsSale = true
            };
            context.ProductPropertyValueDB.Add(ProductPropertyValue);
            context.SaveChanges();
            return ProductPropertyValue;
        }

        /// <summary>
        /// 添加新的属性
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="product"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        private ProductProperty AddProductProperty(EFContext context, JDProductImportTask importTask, Product product, string propertyName)
        {
            ProductProperty productProperty = new ProductProperty()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                ProductID = product.ID,
                Name = propertyName,
            };
            context.ProductPropertyDB.Add(productProperty);
            context.SaveChanges();
            return productProperty;
        }

        /// <summary>
        /// 添加新的商品
        /// </summary>
        /// <param name="productCode"></param>
        /// <param name="importTask"></param>
        /// <param name="skuInfo"></param>
        /// <returns></returns>
        private Product AddNewProduct(EFContext context, string productCode, JDProductImportTask importTask, GetPrdBaseInfo_Model skuInfo)
        {
            Product product = new Product();
            product.Creator = importTask.Creator;
            product.CreatorID = importTask.CreatorID;
            product.Updator = importTask.Updator;
            product.UpdatorID = importTask.UpdatorID;
            product.ProductSource = ProductSource.ThirdPartProduct;
            product.ProductSource3TP = ProductSource3TP.RMIS;
            product.ProductPrepaidType = ProductPrepaidType.Common;
            product.MallID = importTask.MallID;
            product.ShopID = importTask.ShopID;
            product.ChannelID = importTask.ChannelID;
            product.DeliverTemplateID = importTask.DeliverTemplateID;
            product.DeliverType = DeliverType.Logistics;
            product.Name = skuInfo.c_name;
            product.Code = productCode;
            product.Price = Convert.ToDecimal(skuInfo.c_price);
            product.Bonus = 0;//默认全金额支付
            product.Unit = string.IsNullOrEmpty(skuInfo.c_basic_unit) ? "个" : skuInfo.c_basic_unit;
            product.StoreCount = 0;
            product.HasQtyLimit = false;
            product.QtyLimit = 0;
            product.ExpensesType = ExpensesType.CashAndPoints;
            context.ProductDB.Add(product);
            context.SaveChanges();
            return product;
        }

        #endregion

    }
}
