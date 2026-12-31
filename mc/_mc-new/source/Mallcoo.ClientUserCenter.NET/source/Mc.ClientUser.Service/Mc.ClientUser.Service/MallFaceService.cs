using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class MallFaceService
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MallBaseFaceRepo mallBaseFaceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallBaseFaceRepo>();
            }
        }

        private static MallFaceRepo mallFaceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallFaceRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        #endregion

        ///// <summary>
        ///// 通过人脸获取用户信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<GetUserIDByFaceResponse> GetBaseFaceBindUser(GetUserIDByFaceRequest request, long userID = 0)
        //{
        //    GetUserIDByFaceResponse res = new GetUserIDByFaceResponse();
        //    res.Data = new MallFaceCModel();

        //    try
        //    {
        //        if (!string.IsNullOrEmpty(request.FaceID) && request.VendorID.HasValue)
        //        {
        //            var mallFace = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == request.FaceID && t.VendorID == request.VendorID.Value && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //            if (mallFace != null)
        //            {
        //                var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == mallFace.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //                if (mallBaseFace != null)
        //                {
        //                    if (mallBaseFace.UserID > 0)
        //                    {
        //                        res.Data.UserID = mallBaseFace.UserID;
        //                        return res;
        //                    }
        //                }
        //                else
        //                {
        //                    MallBaseFace mallBaseFaceObj = new MallBaseFace()
        //                    {
        //                        MallID = request.MallID,
        //                        BaseFaceID = mallFace.BaseFaceID
        //                    };

        //                    if (userID > 0)
        //                    {
        //                        mallBaseFaceObj.UserID = userID;
        //                    }
        //                    //添加MallBaseFace
        //                    await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
        //                }
        //            }
        //            else
        //            {
        //                if (!string.IsNullOrEmpty(request.FaceImg))
        //                {
        //                    //调用3rd的商场基准人脸识别接口
        //                    var matchFace = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = request.MallID, pictures = new List<string>() { request.FaceImg } });
        //                    if (matchFace.Code == 1)
        //                    {
        //                        if (matchFace.Data != null && !string.IsNullOrWhiteSpace(matchFace.Data.BaseFaceID))
        //                        {
        //                            List<MallFace> list = new List<MallFace>()
        //                            {
        //                             new MallFace()
        //                             {
        //                                MallID = request.MallID,
        //                                BaseFaceID = matchFace.Data.BaseFaceID,
        //                                FaceID = request.FaceID,
        //                                VendorID = request.VendorID.Value,
        //                                FaceImg = request.FaceImg,
        //                                Age = matchFace.Data.Age,
        //                                Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
        //                             }
        //                            ,new MallFace()
        //                            {
        //                                MallID = request.MallID,
        //                                BaseFaceID = matchFace.Data.BaseFaceID,
        //                                FaceID = request.FaceID,
        //                                VendorID = request.VendorID.Value,
        //                                FaceImg = request.FaceImg,
        //                                Age = matchFace.Data.Age,
        //                                Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
        //                            }
        //                            };
        //                            //添加MallFace
        //                            await mallFaceRepo.InsertBatchAsync(list);

        //                            //添加MallFace
        //                            await mallFaceRepo.InsertAsync(new MallFace()
        //                            {
        //                                MallID = request.MallID,
        //                                BaseFaceID = matchFace.Data.BaseFaceID,
        //                                FaceID = request.FaceID,
        //                                VendorID = request.VendorID.Value,
        //                                FaceImg = request.FaceImg,
        //                                Age = matchFace.Data.Age,
        //                                Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
        //                            });

        //                            var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == matchFace.Data.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //                            if (mallBaseFace != null)
        //                            {
        //                                if (mallBaseFace.UserID > 0)
        //                                {
        //                                    res.Data.UserID = mallBaseFace.UserID;
        //                                    return res;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                ////添加MallFace
        //                                //await mallFaceRepo.InsertAsync(new MallFace()
        //                                //{
        //                                //    MallID = request.MallID,
        //                                //    BaseFaceID = matchFace.Data.BaseFaceID,
        //                                //    FaceID = request.FaceID,
        //                                //    VendorID = request.VendorID.Value,
        //                                //    FaceImg = request.FaceImg,
        //                                //    Age = matchFace.Data.Age,
        //                                //    Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
        //                                //});

        //                                MallBaseFace mallBaseFaceObj = new MallBaseFace()
        //                                {
        //                                    MallID = request.MallID,
        //                                    BaseFaceID = matchFace.Data.BaseFaceID
        //                                };

        //                                if (userID > 0)
        //                                {
        //                                    mallBaseFaceObj.UserID = userID;
        //                                }
        //                                //添加MallBaseFace
        //                                await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        res.Code = matchFace.Code;
        //                        res.Message = matchFace.Message;
        //                        return res;
        //                    }
        //                }
        //            }
        //        }

        //        if (string.IsNullOrEmpty(request.FaceID) && !string.IsNullOrEmpty(request.FaceImg))
        //        {
        //            //调用3rd的商场基准人脸识别接口
        //            var matchFace1 = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = request.MallID, pictures = new List<string>() { request.FaceImg } });
        //            if (matchFace1.Code == 1)
        //            {
        //                if (matchFace1.Data != null && !string.IsNullOrWhiteSpace(matchFace1.Data.BaseFaceID))
        //                {
        //                    var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == matchFace1.Data.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //                    if (mallBaseFace != null)
        //                    {
        //                        if (mallBaseFace.UserID > 0)
        //                        {
        //                            res.Data.UserID = mallBaseFace.UserID;
        //                            return res;
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                res.Code = matchFace1.Code;
        //                res.Message = matchFace1.Message;
        //                return res;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = -1;
        //        res.Message = ex.Message;
        //        return res;
        //    }
        //    return res;
        //}

        /// <summary>
        /// MallFace用户信息字符串转对象
        /// </summary>
        /// <param name="mallFaceUserInfo"></param>
        /// <param name="mallFaceUserInfoStr"></param>
        /// <returns></returns>
        public static async Task MergeFaceUserInfo(MallFace mallFaceUserInfo, string mallFaceUserInfoStr)
        {
            if (mallFaceUserInfo == null)
            {
                mallFaceUserInfo = new MallFace();
            }
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(mallFaceUserInfoStr))
            {
                JToken jodetail = JToken.Parse(mallFaceUserInfoStr);

                foreach (JProperty jp in jodetail)
                {
                    var k = jp.Name;
                    var v = jp.Value.ToString();
                    if (!userinfoDic.Keys.Contains(k))
                    {
                        userinfoDic.Add(k, v);
                    }
                }
            }

            string temp = "";
            if (userinfoDic.Keys.Contains(nameof(MallFace.Age)))
            {
                temp = userinfoDic[nameof(MallFace.Age)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    mallFaceUserInfo.Age = null;
                }
                else
                {
                    int age = 0;
                    if (int.TryParse(temp, out age))
                    {
                        mallFaceUserInfo.Age = age;
                    }
                }
            }

            // userinfo.Gender = mallcardcmodel.Gender;
            if (userinfoDic.Keys.Contains(nameof(MallFace.Gender)))
            {
                temp = userinfoDic[nameof(MallFace.Gender)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    mallFaceUserInfo.Gender = null;
                }
                else
                {
                    Mall.Enum.GenderType gender = 0;
                    if (Mall.Enum.GenderType.TryParse(temp, out gender))
                    {
                        mallFaceUserInfo.Gender = gender;
                    }
                }
            }
        }
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<GetMallFaceDModel>> GetBaseFaceBindUser(GetMallFaceRequest request)
        {
            ResponseModel<GetMallFaceDModel> res = new ResponseModel<GetMallFaceDModel>();
            res.Data = new GetMallFaceDModel();
            try
            {
                if (!string.IsNullOrEmpty(request.FaceID) && request.VendorID.HasValue)
                {
                    var mallFace = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == request.FaceID && t.VendorID == request.VendorID.Value && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallFace != null)
                    {
                        var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == mallFace.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (mallBaseFace != null)
                        {
                            res.Data.BaseFaceID = mallBaseFace.BaseFaceID;
                            if (mallBaseFace.UserID > 0)
                            {
                                res.Data.UserID = mallBaseFace.UserID;
                                return res;
                            }
                        }
                        else
                        {
                            MallBaseFace mallBaseFaceObj = new MallBaseFace()
                            {
                                MallID = request.MallID,
                                BaseFaceID = mallFace.BaseFaceID
                            };

                            if (request.UserID > 0)
                            {
                                mallBaseFaceObj.UserID = request.UserID;
                            }

                            res.Data.UserID = mallBaseFaceObj.UserID;
                            res.Data.BaseFaceID = mallBaseFaceObj.BaseFaceID;
                            //添加MallBaseFace
                            await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
                        }
                    }
                    else
                    {
                        //获取商场配置（人脸识别基准厂商配置）
                        var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                        if (mallConfig != null && mallConfig.FaceBaseVendorType != 0 && (FaceVendorType)mallConfig.FaceBaseVendorType == request.VendorID.Value)
                        {
                            res.Data.BaseFaceID = request.FaceID;
                            res.Data.BaseVendorID = request.VendorID.Value;

                            //添加MallFace(厂商)
                            await mallFaceRepo.InsertAsync(new MallFace()
                            {
                                MallID = request.MallID,
                                BaseFaceID = request.FaceID,
                                FaceID = request.FaceID,
                                VendorID = request.VendorID.Value,
                                FaceImg = request.FaceImg,
                                Age = request.Age,
                                Gender = request.Gender
                            });

                            var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == request.FaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (mallBaseFace != null)
                            {
                                if (mallBaseFace.UserID > 0)
                                {
                                    res.Data.UserID = mallBaseFace.UserID;
                                    return res;
                                }
                            }
                            else
                            {
                                MallBaseFace mallBaseFaceObj = new MallBaseFace()
                                {
                                    MallID = request.MallID,
                                    BaseFaceID = request.FaceID
                                };

                                if (request.UserID > 0)
                                {
                                    res.Data.UserID = request.UserID;
                                    mallBaseFaceObj.UserID = request.UserID;
                                }
                                //添加MallBaseFace
                                await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(request.FaceImg))
                            {
                                //调用3rd的商场基准人脸识别接口
                                var matchFace = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = request.MallID, pictures = new List<string>() { request.FaceImg } });
                                if (matchFace.Code == 1)
                                {
                                    if (matchFace.Data != null && !string.IsNullOrWhiteSpace(matchFace.Data.BaseFaceID))
                                    {
                                        res.Data.BaseFaceID = matchFace.Data.BaseFaceID;
                                        res.Data.BaseVendorID = (ClientUser.Enum.FaceVendorType)matchFace.Data.FaceVendorType;
                                        var mallFace1 = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == matchFace.Data.BaseFaceID && t.VendorID == (ClientUser.Enum.FaceVendorType)matchFace.Data.FaceVendorType && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                        if (mallFace1 == null)
                                        {
                                            //添加MallFace(基准厂商)
                                            await mallFaceRepo.InsertAsync(new MallFace()
                                            {
                                                MallID = request.MallID,
                                                BaseFaceID = matchFace.Data.BaseFaceID,
                                                FaceID = matchFace.Data.BaseFaceID,
                                                VendorID = (ClientUser.Enum.FaceVendorType)matchFace.Data.FaceVendorType,
                                                FaceImg = request.FaceImg,
                                                Age = matchFace.Data.Age,
                                                Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
                                            });
                                        }

                                        var mallFace2 = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == matchFace.Data.BaseFaceID && t.VendorID == request.VendorID.Value && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                        if (mallFace2 != null)
                                        {
                                            res.Code = CodeEnum.FaceImgAndFaceIDNotMatching.GetValue();
                                            res.Message = CodeEnum.FaceImgAndFaceIDNotMatching.GetDesc();
                                            return res;
                                        }

                                        //添加MallFace(厂商)
                                        await mallFaceRepo.InsertAsync(new MallFace()
                                        {
                                            MallID = request.MallID,
                                            BaseFaceID = matchFace.Data.BaseFaceID,
                                            FaceID = request.FaceID,
                                            VendorID = request.VendorID.Value,
                                            FaceImg = request.FaceImg,
                                            Age = request.Age,
                                            Gender = request.Gender
                                        });

                                        var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == matchFace.Data.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                        if (mallBaseFace != null)
                                        {
                                            if (mallBaseFace.UserID > 0)
                                            {
                                                res.Data.UserID = mallBaseFace.UserID;
                                                return res;
                                            }
                                        }
                                        else
                                        {
                                            ////添加MallFace
                                            //await mallFaceRepo.InsertAsync(new MallFace()
                                            //{
                                            //    MallID = request.MallID,
                                            //    BaseFaceID = matchFace.Data.BaseFaceID,
                                            //    FaceID = request.FaceID,
                                            //    VendorID = request.VendorID.Value,
                                            //    FaceImg = request.FaceImg,
                                            //    Age = matchFace.Data.Age,
                                            //    Gender = matchFace.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace.Data.Gender : Mall.Enum.GenderType.Unknown
                                            //});

                                            MallBaseFace mallBaseFaceObj = new MallBaseFace()
                                            {
                                                MallID = request.MallID,
                                                BaseFaceID = matchFace.Data.BaseFaceID
                                            };

                                            if (request.UserID > 0)
                                            {
                                                res.Data.UserID = request.UserID;
                                                mallBaseFaceObj.UserID = request.UserID;
                                            }
                                            //添加MallBaseFace
                                            await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
                                        }
                                    }
                                }
                                else
                                {
                                    res.Code = matchFace.Code;
                                    res.Message = matchFace.Message;
                                    return res;
                                }
                            }
                        }

                    }
                }

                if (string.IsNullOrEmpty(request.FaceID) && !string.IsNullOrEmpty(request.FaceImg))
                {
                    //调用3rd的商场基准人脸识别接口
                    var matchFace1 = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = request.MallID, pictures = new List<string>() { request.FaceImg } });
                    if (matchFace1.Code == 1)
                    {
                        if (matchFace1.Data != null && !string.IsNullOrWhiteSpace(matchFace1.Data.BaseFaceID))
                        {
                            res.Data.BaseFaceID = matchFace1.Data.BaseFaceID;
                            res.Data.BaseVendorID = (ClientUser.Enum.FaceVendorType)matchFace1.Data.FaceVendorType;
                            var mallFace = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == matchFace1.Data.BaseFaceID && t.VendorID == (ClientUser.Enum.FaceVendorType)matchFace1.Data.FaceVendorType && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (mallFace == null)
                            {
                                //添加MallFace(基准厂商)
                                await mallFaceRepo.InsertAsync(new MallFace()
                                {
                                    MallID = request.MallID,
                                    BaseFaceID = matchFace1.Data.BaseFaceID,
                                    FaceID = matchFace1.Data.BaseFaceID,
                                    VendorID = (ClientUser.Enum.FaceVendorType)matchFace1.Data.FaceVendorType,
                                    FaceImg = request.FaceImg,
                                    Age = matchFace1.Data.Age,
                                    Gender = matchFace1.Data.Gender.HasValue ? (Mall.Enum.GenderType)matchFace1.Data.Gender : Mall.Enum.GenderType.Unknown
                                });
                            }

                            var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == matchFace1.Data.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (mallBaseFace != null)
                            {
                                if (mallBaseFace.UserID > 0)
                                {
                                    res.Data.UserID = mallBaseFace.UserID;
                                    return res;
                                }
                            }
                            else
                            {
                                MallBaseFace mallBaseFaceObj = new MallBaseFace()
                                {
                                    MallID = request.MallID,
                                    BaseFaceID = matchFace1.Data.BaseFaceID
                                };

                                if (request.UserID > 0)
                                {
                                    res.Data.UserID = request.UserID;
                                    mallBaseFaceObj.UserID = request.UserID;
                                }
                                //添加MallBaseFace
                                await mallBaseFaceRepo.InsertAsync(mallBaseFaceObj);
                            }
                        }
                    }
                    else
                    {
                        res.Code = matchFace1.Code;
                        res.Message = matchFace1.Message;
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
            return res;
        }

        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserIDByFaceResponse> GetUserIDByFace(GetUserIDByFaceRequest request)
        {
            GetUserIDByFaceResponse res = new GetUserIDByFaceResponse();
            res.Data = new MallFaceCModel();

            if (request == null || request.MallID <= 0 || (string.IsNullOrEmpty(request.FaceID) && string.IsNullOrEmpty(request.FaceImg)) || (!string.IsNullOrEmpty(request.FaceID) && !request.VendorID.HasValue))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.VendorID.HasValue
                && request.VendorID.Value != FaceVendorType.HuangXiaoLu
                && request.VendorID.Value != FaceVendorType.HorizonRobotics
                && request.VendorID.Value != FaceVendorType.Vion
                && request.VendorID.Value != FaceVendorType.Aibee
                && request.VendorID.Value != FaceVendorType.Actiview
                && request.VendorID.Value != FaceVendorType.SenseTime
                && request.VendorID.Value != FaceVendorType.Reconova
                && request.VendorID.Value != FaceVendorType.ZhiMaTech
                )
            {
                res.Code = CodeEnum.VendorIDNotMatching.GetValue();
                res.Message = CodeEnum.VendorIDNotMatching.GetDesc();
                return res;
            }

            var response = await GetBaseFaceBindUser(new GetMallFaceRequest() { MallID = request.MallID, FaceID = request.FaceID, FaceImg = request.FaceImg, VendorID = request.VendorID });
            if (response.Code == CodeEnum.Success.GetValue())
            {
                if (response.Data != null && response.Data.UserID > 0)
                {
                    res.Data.UserID = response.Data.UserID;
                }
                else
                {
                    res.Code = CodeEnum.BindUserIsNullForFace.GetValue();
                    res.Message = CodeEnum.BindUserIsNullForFace.GetDesc();
                }
            }
            else
            {
                res.Code = response.Code;
                res.Message = response.Message;
            }

            return res;
        }

        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BindUserFaceByMobileResponse> BindUserFaceByMobile(BindUserFaceByMobileRequest request)
        {
            BindUserFaceByMobileResponse res = new BindUserFaceByMobileResponse();
            res.Data = new MallFaceCModel();

            if (request == null || request.MallID <= 0 || (request.Type != 1 && request.Type != 2))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.VendorID.HasValue
                && request.VendorID.Value != FaceVendorType.HuangXiaoLu
                && request.VendorID.Value != FaceVendorType.HorizonRobotics
                && request.VendorID.Value != FaceVendorType.Vion
                && request.VendorID.Value != FaceVendorType.Aibee
                && request.VendorID.Value != FaceVendorType.Actiview
                && request.VendorID.Value != FaceVendorType.SenseTime
                && request.VendorID.Value != FaceVendorType.Reconova
                && request.VendorID.Value != FaceVendorType.ZhiMaTech
                )
            {
                res.Code = CodeEnum.VendorIDNotMatching.GetValue();
                res.Message = CodeEnum.VendorIDNotMatching.GetDesc();
                return res;
            }

            #region 绑定人脸与用户关系发布订阅
            //绑定人脸与用户关系发布订阅
            ClientUser.MQ.Model.MQBindUserFace mqBindUserFace = new MQ.Model.MQBindUserFace()
            {
                MallID = request.MallID,
                FaceID = request.FaceID,
                FaceImg = request.FaceImg,
                VendorID = request.VendorID,
                Type = request.Type,
                Mobile = request.Mobile,
                UserInfo = request.UserInfo,
                CreateTime = DateTime.Now
            };
            //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");
            #endregion

            if (request.Type == 1)
            {
                if (string.IsNullOrEmpty(request.Mobile) || string.IsNullOrEmpty(request.FaceID) || string.IsNullOrEmpty(request.FaceImg) || !request.VendorID.HasValue)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                long userID = 0;
                var resUser = await UserService.GetUser(new UserGetRequest() { MallID = request.MallID, Mobile = request.Mobile });
                if (resUser.Code == CodeEnum.Success.GetValue())
                {
                    if (resUser.Data != null && resUser.Data.ID > 0)
                    {
                        userID = resUser.Data.ID;
                    }
                }
                else if (resUser.Code == CodeEnum.UserIsNull.GetValue())
                {
                    var postUserRes = await UserService.PostUser(new UserPostRequestV2() { UserPostCModel = new UserPostCModel() { MallID = request.MallID, Mobile = request.Mobile } });
                    if (postUserRes.Code != CodeEnum.Success.GetValue())
                    {
                        res.Code = postUserRes.Code;
                        res.Message = postUserRes.Message;
                        return res;
                    }
                    userID = postUserRes.Data;
                }
                else
                {
                    res.Code = resUser.Code;
                    res.Message = resUser.Message;
                    return res;
                }

                if (userID > 0)
                {
                    MallFace mallFaceObj = new MallFace();
                    await MergeFaceUserInfo(mallFaceObj, request.UserInfo);
                    var response = await GetBaseFaceBindUser(new GetMallFaceRequest() { MallID = request.MallID, FaceID = request.FaceID, FaceImg = request.FaceImg, VendorID = request.VendorID, UserID = userID, Age = mallFaceObj.Age, Gender = mallFaceObj.Gender });
                    if (response.Code != CodeEnum.Success.GetValue())
                    {
                        res.Code = response.Code;
                        res.Message = response.Message;
                        return res;
                    }

                    mqBindUserFace.UserID = userID;
                    mqBindUserFace.BaseFaceID = response.Data.BaseFaceID;
                    mqBindUserFace.BaseVendorID = response.Data.BaseVendorID;
                    //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");

                    var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == userID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallBaseFace != null)
                    {
                        if (mallBaseFace.BaseFaceID != response.Data.BaseFaceID)
                        {
                            mqBindUserFace.IsSuccess = false;
                            BindUserFacePub.Pub(mqBindUserFace);
                            //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");

                            res.Code = CodeEnum.UserIsBindForFace.GetValue();
                            res.Message = CodeEnum.UserIsBindForFace.GetDesc();
                            return res;
                        }
                    }
                    else
                    {
                        var mallBaseFace1 = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == response.Data.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                        if (mallBaseFace1 != null)
                        {
                            if (mallBaseFace1.UserID == 0)
                            {
                                await mallBaseFaceRepo.FindOneAndUpdateAsync(t => t.ID == mallBaseFace1.ID, MallBaseFaceRepo.Update.Set(t => t.UserID, userID).Set(t => t.UpdateTime, DateTime.Now));
                            }
                            else if (mallBaseFace1.UserID > 0 && mallBaseFace1.UserID != userID)
                            {
                                mqBindUserFace.IsSuccess = false;
                                BindUserFacePub.Pub(mqBindUserFace);
                                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");

                                res.Code = CodeEnum.FaceIsBindForFace.GetValue();
                                res.Message = CodeEnum.FaceIsBindForFace.GetDesc();
                                return res;
                            }
                        }
                    }

                    res.Data.UserID = userID;
                }
            }
            else
            {
                if ((string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.FaceID)) || (!string.IsNullOrEmpty(request.FaceID) && (!request.VendorID.HasValue || string.IsNullOrEmpty(request.FaceImg))))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");

                if (!string.IsNullOrEmpty(request.Mobile))
                {
                    var resUser = await UserService.GetUser(new UserGetRequest() { MallID = request.MallID, Mobile = request.Mobile });
                    if (resUser.Code == CodeEnum.Success.GetValue())
                    {
                        if (resUser.Data != null && resUser.Data.ID > 0)
                        {
                            var mbfase1 = await mallBaseFaceRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UserID == resUser.Data.ID && t.Status == Mall.Enum.Status.Normal, MallBaseFaceRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                            if (mbfase1 != null && mbfase1.UserID > 0)
                            {
                                res.Data.UserID = mbfase1.UserID;
                            }
                        }
                    }
                    else
                    {
                        res.Code = resUser.Code;
                        res.Message = resUser.Message;
                        return res;
                    }
                }

                if (!string.IsNullOrEmpty(request.FaceID))
                {
                    var mallFace = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == request.FaceID && t.VendorID == request.VendorID.Value && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallFace != null)
                    {
                        var mbfase = await mallBaseFaceRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.BaseFaceID == mallFace.BaseFaceID && t.Status == Mall.Enum.Status.Normal, MallBaseFaceRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                        if (string.IsNullOrEmpty(request.Mobile) && mbfase != null && mbfase.UserID > 0)
                        {
                            res.Data.UserID = mbfase.UserID;
                        }
                    }
                }
            }

            mqBindUserFace.IsSuccess = true;
            BindUserFacePub.Pub(mqBindUserFace);
            //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBindUserFace), "face.binduserface", "face");

            return res;
        }

        /// <summary>
        /// 通过人脸ID(FaceID)获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserIDByFaceIDResponse> GetUserIDByFaceID(GetUserIDByFaceIDRequest request)
        {
            GetUserIDByFaceIDResponse res = new GetUserIDByFaceIDResponse();
            res.Data = new MallFaceCModel();

            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.FaceID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.VendorID != FaceVendorType.HuangXiaoLu
                && request.VendorID != FaceVendorType.HorizonRobotics
                && request.VendorID != FaceVendorType.Vion
                && request.VendorID != FaceVendorType.Aibee
                && request.VendorID != FaceVendorType.Actiview
                && request.VendorID != FaceVendorType.SenseTime
                && request.VendorID != FaceVendorType.Reconova
                && request.VendorID != FaceVendorType.ZhiMaTech
                )
            {
                res.Code = CodeEnum.VendorIDNotMatching.GetValue();
                res.Message = CodeEnum.VendorIDNotMatching.GetDesc();
                return res;
            }

            var mallFace = await mallFaceRepo.GetAsync(t => t.MallID == request.MallID && t.FaceID == request.FaceID && t.VendorID == request.VendorID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallFace != null)
            {
                var mallBaseFace = await mallBaseFaceRepo.GetAsync(t => t.MallID == request.MallID && t.BaseFaceID == mallFace.BaseFaceID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallBaseFace != null)
                {
                    if (mallBaseFace.UserID > 0)
                    {
                        res.Data.UserID = mallBaseFace.UserID;
                    }
                    else
                    {
                        res.Code = CodeEnum.BindUserIsNullForFace.GetValue();
                        res.Message = CodeEnum.BindUserIsNullForFace.GetDesc();
                    }
                }
                else
                {
                    res.Code = CodeEnum.BindUserIsNullForFace.GetValue();
                    res.Message = CodeEnum.BindUserIsNullForFace.GetDesc();
                }
            }
            else
            {
                res.Code = CodeEnum.BindUserIsNullForFace.GetValue();
                res.Message = CodeEnum.BindUserIsNullForFace.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 通过UserID获取商场人脸信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallFaceByUserIDResponse> GetMallFaceByUserID(GetMallFaceByUserIDRequest request)
        {
            GetMallFaceByUserIDResponse res = new GetMallFaceByUserIDResponse();
            res.Data = new GetMallBaseFaceCModel();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userRes = await UserService.GetUser(new UserGetRequest() { MallID=request.MallID,UID=request.UserID});
            if (userRes.Code != CodeEnum.Success.GetValue())
            {
                res.Code = userRes.Code;
                res.Message = userRes.Message;
                return res;
            }

            var mallBaseFace = await mallBaseFaceRepo.GetAsync(t=>t.MallID==request.MallID&&t.UserID==request.UserID&&t.Status==Mall.Enum.Status.Normal,readPreference:ReadPreference.PrimaryPreferred);
            if (mallBaseFace != null)
            {
                res.Data.IsBindingFace = true;
                res.Data.MallBaseFace = ModelConverter.ConvertObject<MallBaseFace,MallBaseFaceModel>(mallBaseFace);

                var mallFaceList = await mallFaceRepo.GetListAsync(t=>t.MallID==mallBaseFace.MallID&&t.BaseFaceID==mallBaseFace.BaseFaceID&&t.Status==Mall.Enum.Status.Normal);
                if (mallFaceList != null && mallFaceList.Count > 0)
                {
                    res.Data.MallFaceList = ModelConverter.ConvertObject<List<MallFace>,List<MallFaceModel>>(mallFaceList);
                }
            }

            return res;
        }
    }
}
