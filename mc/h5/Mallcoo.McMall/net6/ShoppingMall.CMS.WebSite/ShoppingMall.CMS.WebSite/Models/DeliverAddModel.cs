using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 运费模板新增视图模型
    /// </summary>
    public class DeliverAddModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 运费模板名称
        /// </summary>
        public string TemplateName { get; set; }

        /// <summary>
        /// 发货省
        /// </summary>
        public int Shen { get; set; }

        /// <summary>
        /// 发货市
        /// </summary>
        public int Shi { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public int Qu { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public int SendTime { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public int Shipping { get; set; }

        /// <summary>
        /// 满额包邮方式
        /// </summary>
        public SatisfyPinkageType SatisfyPinkageType { get; set; }

        /// <summary>
        /// 是否快递
        /// </summary>
        public bool IsKuaiDi { get; set; }

        /// <summary>
        /// 是否EMS
        /// </summary>
        public bool IsEMS { get; set; }

        /// <summary>
        /// 是否平邮
        /// </summary>
        public bool IsPingYou { get; set; }

        /// <summary>
        /// 是否京东速配
        /// </summary>
        public bool IsJDSend { get; set; }

        /// <summary>
        /// 是否是京东自营商品
        /// </summary>
        public bool IsJDProduct { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 商铺ID
        /// </summary>
        public long ShopId { get; set; }

        #region 快递

        /// <summary>
        /// 快递区域
        /// </summary>
        public List<string> KuaiDiArea { get; set; }

        /// <summary>
        /// 快递首件金额
        /// </summary>
        public List<int> KuaiDiFirstNumber { get; set; }
        /// <summary>
        /// 快递首件金额
        /// </summary>
        public List<decimal> KuaiDiFirstAmount { get; set; }
        /// <summary>
        /// 快递次件数量
        /// </summary>
        public List<int> KuaiDiNextNumber { get; set; }
        /// <summary>
        /// 快递次件金额
        /// </summary>
        public List<decimal> KuaiDiNextAmount { get; set; }
        /// <summary>
        /// 快递满XX包邮
        /// </summary>
        public List<decimal?> KuaiDiSatisfyPinkage { get; set; }

        #endregion

        #region EMS

        /// <summary>
        /// EMS区域
        /// </summary>
        public List<string> EMSArea { get; set; }
        /// <summary>
        /// EMS首件数量
        /// </summary>
        public List<int> EMSFirstNumber { get; set; }
        /// <summary>
        /// EMS首件金额
        /// </summary>
        public List<decimal> EMSFirstAmount { get; set; }
        /// <summary>
        /// EMS续件数量
        /// </summary>
        public List<int> EMSNextNumber { get; set; }
        /// <summary>
        /// EMS续件金额
        /// </summary>
        public List<decimal> EMSNextAmount { get; set; }
        /// <summary>
        /// EMS满XX包邮
        /// </summary>
        public List<decimal?> EMSSatisfyPinkage { get; set; }

        #endregion

        #region 平邮

        /// <summary>
        /// 平邮区域
        /// </summary>
        public List<string> PingYouArea { get; set; }
        /// <summary>
        /// 平邮首件数量
        /// </summary>
        public List<int> PingYouFirstNumber { get; set; }
        /// <summary>
        /// 平邮首件金额
        /// </summary>
        public List<decimal> PingYouFirstAmount { get; set; }
        /// <summary>
        /// 平邮续件数量
        /// </summary>
        public List<int> PingYouNextNumber { get; set; }
        /// <summary>
        /// 平邮续件金额
        /// </summary>
        public List<decimal> PingYouNextAmount { get; set; }
        /// <summary>
        /// 平邮满XX包邮
        /// </summary>
        public List<decimal?> PingYouSatisfyPinkage { get; set; }

        #endregion

        #region 京东速配

        /// <summary>
        /// 平邮区域
        /// </summary>
        public List<string> JDSendArea { get; set; }
        /// <summary>
        /// 平邮首件数量
        /// </summary>
        public List<int> JDSendFirstNumber { get; set; }
        /// <summary>
        /// 平邮首件金额
        /// </summary>
        public List<decimal> JDSendFirstAmount { get; set; }
        /// <summary>
        /// 平邮续件数量
        /// </summary>
        public List<int> JDSendNextNumber { get; set; }
        /// <summary>
        /// 平邮续件金额
        /// </summary>
        public List<decimal> JDSendNextAmount { get; set; }
        /// <summary>
        /// 平邮满XX包邮
        /// </summary>
        public List<decimal?> JDSendSatisfyPinkage { get; set; }

        #endregion

        #region 京东自营商品

        /// <summary>
        ///  京东自营区域
        /// </summary>
        public List<string> JDProductArea { get; set; }
        /// <summary>
        ///  京东自营首件数量
        /// </summary>
        public List<int> JDProductFirstNumber { get; set; }
        /// <summary>
        ///  京东自营首件金额
        /// </summary>
        public List<decimal> JDProductFirstAmount { get; set; }
        /// <summary>
        ///  京东自营续件数量
        /// </summary>
        public List<int> JDProductNextNumber { get; set; }
        /// <summary>
        ///  京东自营续件金额
        /// </summary>
        public List<decimal> JDProductNextAmount { get; set; }
        /// <summary>
        ///  京东自营满XX包邮
        /// </summary>
        public List<decimal?> JDProductSatisfyPinkage { get; set; }

        #endregion

        /// <summary>
        /// 层级类别
        /// </summary>
        public TierType TierType { get; set; }

        /// <summary>
        /// 集团id
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 验证
        /// </summary>
        public void Valid()
        {
            if (string.IsNullOrWhiteSpace(this.TemplateName))
            {
                throw new Exception("请选择运费模板名称");
            }
            if (this.Shen == 0)
            {
                throw new Exception("请选择宝贝地址");
            }
            //if (this.SendTime == 0)
            //{
            //    throw new Exception("请选择发货时间");
            //}
            if (this.IsEMS == false && this.IsKuaiDi == false && this.IsPingYou == false && this.IsJDSend == false && this.IsJDProduct == false)
            {
                throw new Exception("请选择一种运送方式");
            }
            if (this.IsJDProduct == true && (this.IsEMS || this.IsKuaiDi || this.IsPingYou || this.IsJDSend))
            {
                throw new Exception("已选择京东自营配送时，不可以继续选择其它配送方式");
            }

            //自定义运费
            if (this.Shipping == (int)ShoulderFreightType.CustomFreight)
            {
                if (this.IsKuaiDi == true)
                {
                    var areaList = new List<int>();
                    for (int i = 0; i < this.KuaiDiArea.Count; i++)
                    {
                        if (i > 0)
                        {
                            if (string.IsNullOrWhiteSpace(this.KuaiDiArea[i]))
                            {
                                throw new Exception("快递运费设置第" + (i + 1) + "行请指定地区");
                            }
                            var t = this.KuaiDiArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            t.Remove(0);
                            if (t.Count == 0)
                            {
                                throw new Exception("快递运费设置第" + (i + 1) + "行请指定地区");
                            }
                            foreach (var item in t)
                            {
                                if (areaList.Contains(item))
                                {
                                    throw new Exception("快递运费设置第" + (i + 1) + "行的地区和前面有重复");
                                }
                                else
                                {
                                    areaList.Add(item);
                                }
                            }
                        }
                    }
                    for (int i = 0; i < this.KuaiDiFirstNumber.Count; i++)
                    {
                        if (this.KuaiDiFirstNumber[i] <= 0)
                        {
                            throw new Exception("快递首件应大于0");
                        }
                    }
                    for (int i = 0; i < this.KuaiDiFirstAmount.Count; i++)
                    {
                        if (this.KuaiDiFirstAmount[i] < 0)
                        {
                            throw new Exception("快递首件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.KuaiDiNextNumber.Count; i++)
                    {
                        if (this.KuaiDiNextNumber[i] < 0)
                        {
                            throw new Exception("快递续件应大于0");
                        }
                        else if (this.KuaiDiNextAmount[i] < 0)
                        {
                            throw new Exception("快递续件运费(元)应大于0");
                        }
                        else if (this.KuaiDiNextNumber[i] <= 0 && this.KuaiDiNextAmount[i] > 0)
                        {
                            throw new Exception("快递续件应大于0");
                        }
                        else if (this.KuaiDiNextNumber[i] > 0 && this.KuaiDiNextAmount[i] < 0)
                        {
                            throw new Exception("快递续件运费(元)应大于0");
                        }
                    }
                    //for (int i = 0; i < this.KuaiDiNextAmount.Count; i++)
                    //{
                    //    if (this.KuaiDiNextAmount[i] < 0)
                    //    {
                    //        throw new Exception("快递续件运费(元)应大于0");
                    //    }
                    //}
                    for (int i = 0; i < this.KuaiDiSatisfyPinkage.Count; i++)
                    {
                        if (this.KuaiDiSatisfyPinkage[i].HasValue && this.KuaiDiSatisfyPinkage[i].Value < 0)
                        {
                            throw new Exception("快递满XX包邮(元)应大于0");
                        }
                    }
                }
                if (this.IsEMS == true)
                {
                    var areaList = new List<int>();
                    for (int i = 0; i < this.EMSArea.Count; i++)
                    {
                        if (i > 0)
                        {
                            if (string.IsNullOrWhiteSpace(this.EMSArea[i]))
                            {
                                throw new Exception("EMS运费设置第" + (i + 1) + "行请指定地区");
                            }
                            var t = this.EMSArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            t.Remove(0);
                            if (t.Count == 0)
                            {
                                throw new Exception("EMS运费设置第" + (i + 1) + "行请指定地区");
                            }
                            foreach (var item in t)
                            {
                                if (areaList.Contains(item))
                                {
                                    throw new Exception("EMS运费设置第" + (i + 1) + "行的地区和前面有重复");
                                }
                                else
                                {
                                    areaList.Add(item);
                                }
                            }
                        }
                    }
                    for (int i = 0; i < this.EMSFirstNumber.Count; i++)
                    {
                        if (this.EMSFirstNumber[i] <= 0)
                        {
                            throw new Exception("EMS首件应大于0");
                        }
                    }
                    for (int i = 0; i < this.EMSFirstAmount.Count; i++)
                    {
                        if (this.EMSFirstAmount[i] < 0)
                        {
                            throw new Exception("EMS首件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.EMSNextNumber.Count; i++)
                    {
                        if (this.EMSNextNumber[i] <= 0)
                        {
                            throw new Exception("EMS续件应大于0");
                        }
                    }
                    for (int i = 0; i < this.EMSNextAmount.Count; i++)
                    {
                        if (this.EMSNextAmount[i] < 0)
                        {
                            throw new Exception("EMS续件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.EMSSatisfyPinkage.Count; i++)
                    {
                        if (this.EMSSatisfyPinkage[i].HasValue && this.EMSSatisfyPinkage[i].Value < 0)
                        {
                            throw new Exception("EMS满XX包邮(元)应大于0");
                        }
                    }
                }
                if (this.IsPingYou == true)
                {
                    var areaList = new List<int>();
                    for (int i = 0; i < this.PingYouArea.Count; i++)
                    {
                        if (i > 0)
                        {
                            if (string.IsNullOrWhiteSpace(this.PingYouArea[i]))
                            {
                                throw new Exception("平邮运费设置第" + (i + 1) + "行请指定地区");
                            }
                            var t = this.PingYouArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            t.Remove(0);
                            if (t.Count == 0)
                            {
                                throw new Exception("平邮运费设置第" + (i + 1) + "行请指定地区");
                            }
                            foreach (var item in t)
                            {
                                if (areaList.Contains(item))
                                {
                                    throw new Exception("平邮运费设置第" + (i + 1) + "行的地区和前面有重复");
                                }
                                else
                                {
                                    areaList.Add(item);
                                }
                            }
                        }
                    }
                    for (int i = 0; i < this.PingYouFirstNumber.Count; i++)
                    {
                        if (this.PingYouFirstNumber[i] <= 0)
                        {
                            throw new Exception("平邮首件应大于0");
                        }
                    }
                    for (int i = 0; i < this.PingYouFirstAmount.Count; i++)
                    {
                        if (this.PingYouFirstAmount[i] < 0)
                        {
                            throw new Exception("平邮首件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.PingYouNextNumber.Count; i++)
                    {
                        if (this.PingYouNextNumber[i] <= 0)
                        {
                            throw new Exception("平邮续件应大于0");
                        }
                    }
                    for (int i = 0; i < this.PingYouNextAmount.Count; i++)
                    {
                        if (this.PingYouNextAmount[i] < 0)
                        {
                            throw new Exception("平邮续件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.PingYouSatisfyPinkage.Count; i++)
                    {
                        if (this.PingYouSatisfyPinkage[i].HasValue && this.PingYouSatisfyPinkage[i].Value < 0)
                        {
                            throw new Exception("平邮满XX包邮(元)应大于0");
                        }
                    }
                }

                if (this.IsJDSend == true)
                {
                    var areaList = new List<int>();
                    for (int i = 0; i < this.JDSendArea.Count; i++)
                    {
                        if (i > 0)
                        {
                            if (string.IsNullOrWhiteSpace(this.JDSendArea[i]))
                            {
                                throw new Exception("京东速配运费设置第" + (i + 1) + "行请指定地区");
                            }
                            var t = this.JDSendArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            t.Remove(0);
                            if (t.Count == 0)
                            {
                                throw new Exception("京东速配运费设置第" + (i + 1) + "行请指定地区");
                            }
                            foreach (var item in t)
                            {
                                if (areaList.Contains(item))
                                {
                                    throw new Exception("京东速配运费设置第" + (i + 1) + "行的地区和前面有重复");
                                }
                                else
                                {
                                    areaList.Add(item);
                                }
                            }
                        }
                    }
                    for (int i = 0; i < this.JDSendFirstNumber.Count; i++)
                    {
                        if (this.JDSendFirstNumber[i] <= 0)
                        {
                            throw new Exception("京东速配首件应大于0");
                        }
                    }
                    for (int i = 0; i < this.JDSendFirstAmount.Count; i++)
                    {
                        if (this.JDSendFirstAmount[i] < 0)
                        {
                            throw new Exception("京东速配首件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.JDSendNextNumber.Count; i++)
                    {
                        if (this.JDSendNextNumber[i] <= 0)
                        {
                            throw new Exception("京东速配续件应大于0");
                        }
                    }
                    for (int i = 0; i < this.JDSendNextAmount.Count; i++)
                    {
                        if (this.JDSendNextAmount[i] < 0)
                        {
                            throw new Exception("京东速配续件运费(元)应大于0");
                        }
                    }
                    for (int i = 0; i < this.JDSendSatisfyPinkage.Count; i++)
                    {
                        if (this.JDSendSatisfyPinkage[i].HasValue && this.JDSendSatisfyPinkage[i].Value < 0)
                        {
                            throw new Exception("京东速配满XX包邮(元)应大于0");
                        }
                    }
                }

            }
        }

        /// <summary>
        /// 视图模型转成实体模型
        /// </summary>
        /// <returns></returns>
        public DeliverTemplate ToEntity()
        {
            this.Valid();
            var entity = new DeliverTemplate()
            {
                ShopID = this.ShopId,
                ID = this.ID,
                Name = this.TemplateName.Trim(),
                Description = this.Desc,
                ShoulderFreightType = (ShoulderFreightType)this.Shipping,
                SatisfyPinkageType = this.SatisfyPinkageType,
                ProvinceID = this.Shen,
                CityID = this.Shi,
                DistrictID = this.Qu,
                SendTime = this.SendTime,
                TierType = this.TierType,
                Status = (Status)this.Status,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                GroupID = this.GroupID,
            };
            if (this.IsEMS)
            {
                entity.TransportFormTypeList.Add(TransportFormType.EMS);
                if (entity.ShoulderFreightType == ShoulderFreightType.CustomFreight)
                {
                    entity.DetailList.Add(new DeliverTemplateDetail()
                    {
                        AreaIds = new List<int>(),
                        TransportFormType = TransportFormType.EMS,
                        FirstAmount = this.EMSFirstAmount[0],
                        FirstNumber = this.EMSFirstNumber[0],
                        NextAmount = this.EMSNextAmount[0],
                        NextNumber = this.EMSNextNumber[0],
                        SatisfyPinkage = this.EMSSatisfyPinkage[0]
                    });
                    if (this.EMSArea.Count > 1)
                    {
                        for (int i = 1; i < this.EMSArea.Count; i++)
                        {
                            var areaIds = this.EMSArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            areaIds.Remove(0);
                            if (areaIds.Count == 0)
                            {
                                throw new Exception("EMS第" + (i + 1) + "行请指定地区");
                            }
                            entity.DetailList.Add(new DeliverTemplateDetail()
                            {
                                FirstAmount = this.EMSFirstAmount[i],
                                FirstNumber = this.EMSFirstNumber[i],
                                NextAmount = this.EMSNextAmount[i],
                                NextNumber = this.EMSNextNumber[i],
                                SatisfyPinkage = this.EMSSatisfyPinkage[i],
                                AreaIds = areaIds,
                                TransportFormType = TransportFormType.EMS
                            });
                        }
                    }
                }
            }
            if (this.IsKuaiDi)
            {
                entity.TransportFormTypeList.Add(TransportFormType.Express);
                if (entity.ShoulderFreightType == ShoulderFreightType.CustomFreight)
                {
                    entity.DetailList.Add(new DeliverTemplateDetail()
                    {
                        AreaIds = new List<int>(),
                        TransportFormType = TransportFormType.Express,
                        FirstAmount = this.KuaiDiFirstAmount[0],
                        FirstNumber = this.KuaiDiFirstNumber[0],
                        NextAmount = this.KuaiDiNextAmount[0],
                        NextNumber = this.KuaiDiNextNumber[0],
                        SatisfyPinkage = this.KuaiDiSatisfyPinkage[0]
                    });
                    if (this.KuaiDiArea.Count > 1)
                    {
                        for (int i = 1; i < this.KuaiDiArea.Count; i++)
                        {
                            var areaIds = this.KuaiDiArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            areaIds.Remove(0);
                            if (areaIds.Count == 0)
                            {
                                throw new Exception("快递第" + (i + 1) + "行请指定地区");
                            }
                            entity.DetailList.Add(new DeliverTemplateDetail()
                            {
                                FirstAmount = this.KuaiDiFirstAmount[i],
                                FirstNumber = this.KuaiDiFirstNumber[i],
                                NextAmount = this.KuaiDiNextAmount[i],
                                NextNumber = this.KuaiDiNextNumber[i],
                                SatisfyPinkage = this.KuaiDiSatisfyPinkage[i],
                                AreaIds = areaIds,
                                TransportFormType = TransportFormType.Express
                            });
                        }
                    }
                }
            }
            if (this.IsPingYou)
            {
                entity.TransportFormTypeList.Add(TransportFormType.General);
                if (entity.ShoulderFreightType == ShoulderFreightType.CustomFreight)
                {
                    entity.DetailList.Add(new DeliverTemplateDetail()
                    {
                        AreaIds = new List<int>(),
                        TransportFormType = TransportFormType.General,
                        FirstAmount = this.PingYouFirstAmount[0],
                        FirstNumber = this.PingYouFirstNumber[0],
                        NextAmount = this.PingYouNextAmount[0],
                        NextNumber = this.PingYouNextNumber[0],
                        SatisfyPinkage = this.PingYouSatisfyPinkage[0]
                    });
                    if (this.PingYouArea.Count > 1)
                    {
                        for (int i = 1; i < this.PingYouArea.Count; i++)
                        {
                            var areaIds = this.PingYouArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            areaIds.Remove(0);
                            if (areaIds.Count == 0)
                            {
                                throw new Exception("平邮第" + (i + 1) + "行请指定地区");
                            }
                            entity.DetailList.Add(new DeliverTemplateDetail()
                            {
                                FirstAmount = this.PingYouFirstAmount[i],
                                FirstNumber = this.PingYouFirstNumber[i],
                                NextAmount = this.PingYouNextAmount[i],
                                NextNumber = this.PingYouNextNumber[i],
                                SatisfyPinkage = this.PingYouSatisfyPinkage[i],
                                AreaIds = areaIds,
                                TransportFormType = TransportFormType.General
                            });
                        }
                    }
                }
            }
            if (this.IsJDSend)
            {
                entity.TransportFormTypeList.Add(TransportFormType.JDSend);
                if (entity.ShoulderFreightType == ShoulderFreightType.CustomFreight)
                {
                    entity.DetailList.Add(new DeliverTemplateDetail()
                    {
                        AreaIds = new List<int>(),
                        TransportFormType = TransportFormType.JDSend,
                        FirstAmount = 0,
                        FirstNumber = 0,
                        NextAmount = 0,
                        NextNumber = 0,
                        SatisfyPinkage = this.JDSendSatisfyPinkage[0]
                    });
                    if (this.JDSendArea.Count > 1)
                    {
                        for (int i = 1; i < this.JDSendArea.Count; i++)
                        {
                            var areaIds = this.JDSendArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            areaIds.Remove(0);
                            if (areaIds.Count == 0)
                            {
                                throw new Exception("京东速配第" + (i + 1) + "行请指定地区");
                            }
                            entity.DetailList.Add(new DeliverTemplateDetail()
                            {
                                FirstAmount = 0,
                                FirstNumber = 0,
                                NextAmount = 0,
                                NextNumber = 0,
                                SatisfyPinkage = this.JDSendSatisfyPinkage[i],
                                AreaIds = areaIds,
                                TransportFormType = TransportFormType.JDSend
                            });
                        }
                    }
                }
            }
            if (this.IsJDProduct)
            {
                entity.TransportFormTypeList.Add(TransportFormType.JDProduct);
                if (entity.ShoulderFreightType == ShoulderFreightType.CustomFreight)
                {
                    entity.DetailList.Add(new DeliverTemplateDetail()
                    {
                        AreaIds = new List<int>(),
                        TransportFormType = TransportFormType.JDProduct,
                        FirstAmount = 0,
                        FirstNumber = 0,
                        NextAmount = 0,
                        NextNumber = 0,
                        SatisfyPinkage = this.JDProductSatisfyPinkage[0]
                    });
                    if (this.JDProductArea.Count > 1)
                    {
                        for (int i = 1; i < this.JDProductArea.Count; i++)
                        {
                            var areaIds = this.JDProductArea[i].Split(',').Select(r => Convert.ToInt32(r)).ToList();
                            areaIds.Remove(0);
                            if (areaIds.Count == 0)
                            {
                                throw new Exception("京东自营第" + (i + 1) + "行请指定地区");
                            }
                            entity.DetailList.Add(new DeliverTemplateDetail()
                            {
                                FirstAmount = 0,
                                FirstNumber = 0,
                                NextAmount = 0,
                                NextNumber = 0,
                                SatisfyPinkage = this.JDProductSatisfyPinkage[i],
                                AreaIds = areaIds,
                                TransportFormType = TransportFormType.JDProduct
                            });
                        }
                    }
                }
            }
            return entity;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliverAddModel()
        {
            this.KuaiDiArea = new List<string>();
            this.KuaiDiFirstAmount = new List<decimal>();
            this.KuaiDiFirstNumber = new List<int>();
            this.KuaiDiNextAmount = new List<decimal>();
            this.KuaiDiNextNumber = new List<int>();
            this.KuaiDiSatisfyPinkage = new List<decimal?>();
            this.EMSArea = new List<string>();
            this.EMSFirstAmount = new List<decimal>();
            this.EMSFirstNumber = new List<int>();
            this.EMSNextAmount = new List<decimal>();
            this.EMSNextNumber = new List<int>();
            this.KuaiDiSatisfyPinkage = new List<decimal?>();
            this.PingYouArea = new List<string>();
            this.PingYouFirstAmount = new List<decimal>();
            this.PingYouFirstNumber = new List<int>();
            this.PingYouNextAmount = new List<decimal>();
            this.PingYouNextNumber = new List<int>();
            this.PingYouSatisfyPinkage = new List<decimal?>();
            this.JDSendArea = new List<string>();
            this.JDSendFirstAmount = new List<decimal>();
            this.JDSendFirstNumber = new List<int>();
            this.JDSendNextAmount = new List<decimal>();
            this.JDSendNextNumber = new List<int>();
            this.JDSendSatisfyPinkage = new List<decimal?>();
            this.JDProductArea = new List<string>();
            this.JDProductFirstAmount = new List<decimal>();
            this.JDProductFirstNumber = new List<int>();
            this.JDProductNextAmount = new List<decimal>();
            this.JDProductNextNumber = new List<int>();
            this.JDProductSatisfyPinkage = new List<decimal?>();
            this.Status = 1;
            this.SatisfyPinkageType = SatisfyPinkageType.SalePrice;
        }

    }
}