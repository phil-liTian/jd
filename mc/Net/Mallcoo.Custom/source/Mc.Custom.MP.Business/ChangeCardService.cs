using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangeCardlevel;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ChangeCardService : BaseBusiness
    {
        Mc.ClientUser.Service.Client.APIClient userclient = Mc.ClientUser.Service.Client.APIClient.GetInstance;

        private MString_CustomRepostory<ChangeCardLevel> changeCardLevel => RepositoryContainer.Resolve<MString_CustomRepostory<ChangeCardLevel>>();
        //private MLong_CustomRepostory<ChangeCardLevel> changeCardLevel => RepositoryContainer.Resolve<MLong_CustomRepostory<ChangeCardLevel>>();
        public async Task<string> changeMallCard(long mallid, DataTable tab, string operatingName)
        {
            ConcurrentBag<ChangeCardLevel> logs = new ConcurrentBag<ChangeCardLevel>();
            StringBuilder message = new StringBuilder();
            if (!tab.Columns.Contains("手机号") || !tab.Columns.Contains("会员等级名称"))
            {
                throw new Exception("请按模板格式导入数据！");
            }

            if (tab.Rows.Count == 0)
            {
                throw new Exception("请确保excel中至少有一条需要更新的会员信息！！");
            }
            if (tab.Rows.Count > 500)
            {
                throw new Exception("单次最多导入500条数据！！！");
            }
            var listrows = tab.AsEnumerable().GroupBy(x => x["手机号"]).Where(x => x.Count() > 1).Select(x =>
            {
                var Strrows = string.Join("、", x.Select(k => tab.Rows.IndexOf(k) + 2));
                message.Append($"<p class='error'>手机号{x.Key}在{Strrows }行重复出现！</p>");
                return new { rowIndexs = Strrows, mobild = x.Key };
            }).ToList();
            if (listrows.Count > 0)
            {
                return message.ToString();
            }
            int index = 0;

            var allcards = await userclient.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallid
            });
            if (allcards.Code == 1 && allcards.Data != null)
            {
                List<Task> allTask = new List<Task>();
                foreach (DataRow dr in tab.Rows)
                {
                    index++;
                    int thenIndex = index;
                    allTask.Add(Task.Run(async () =>
                    {
                        string mobile = dr["手机号"] + "";
                        string cardName = dr["会员等级名称"] + "";
                        try
                        {
                            string tempmsg = string.Empty;

                            if (string.IsNullOrEmpty(mobile))
                            {
                                tempmsg = $"<p class='error'>第{thenIndex}行手机号码为空！</p>";
                                logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, Index = thenIndex });
                                return;
                            }

                            if (!IsMobile(mobile))
                            {
                                tempmsg = $"<p class='error'>第{thenIndex}行手机号格式错误！</p>";
                                logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, Index = thenIndex });
                                return;
                            }

                            if (string.IsNullOrEmpty(cardName))
                            {
                                tempmsg = $"<p class='error'>第{thenIndex}行卡名称为空！</p>";
                                logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, Index = thenIndex });
                                return;
                            }
                            var mallcard = await userclient.GetMallCardAsync(new MallCardGetRequest()
                            {
                                Mobile = mobile,
                                MallID = mallid
                            });

                            if (mallcard.Code == 1 && mallcard.Data != null)
                            {
                                tempmsg = await updateUserCard(allcards, mobile, cardName, mallid, thenIndex);
                                logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                return;
                            }

                            else if (mallcard.Code == 403)//未开通线上会员卡或已冻结
                            {
                                if (mallcard.Data != null && mallcard.Data.SyncState != ClientUser.Enum.SyncState.Success && mallcard.Data.SyncState != ClientUser.Enum.SyncState.NotExis)
                                {
                                    tempmsg = $"<p class='error'>第{thenIndex}行异步开卡失败：{mallcard.Data.SyncMsg}！</p>";
                                    logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                    return;
                                }
                                var aftercard = allcards.Data.FirstOrDefault(x => x.Title == cardName);
                                if (aftercard == null)
                                {
                                    tempmsg = $"<p class='error'>第{thenIndex}行未匹配到卡名称为{cardName}的卡等级！</p>";
                                    logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                    return;
                                }
                                var opencardresult = await userclient.PostMallCardAsync(new MallCardPostRequestV2()
                                {
                                    MallCardPostCModel = new MallCardPostCModel()
                                    {
                                        Mobile = mobile,
                                        CardTypeID = aftercard.ID,
                                        BusinessSourceID = 20000,
                                        BusinessSourceData = "MP导入",
                                        MallID = mallid,
                                        Updator = CurrentUser.UserName,
                                        UpdatorID = CurrentUser.UserId
                                    }
                                });
                                if (opencardresult.Code != 1)
                                {
                                    tempmsg = $"<p class='error'>第{thenIndex}行开卡失败：{opencardresult.Message}！</p>";
                                    logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                    return;
                                }
                                else
                                {
                                    //mallcard = await userclient.GetMallCardAsync(new MallCardGetRequest()
                                    //{
                                    //    Mobile = mobile,
                                    //    MallID = mallid
                                    //});

                                    //if (mallcard.Code == 1 && mallcard.Data != null)
                                    //{
                                    //    tempmsg = $"<p>第{thenIndex}行,手机号：{mobile}更新会员信息成功！</p>";
                                    //    logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                    //    return;
                                    //}
                                    //else
                                    //{
                                    tempmsg = $"<p>第{thenIndex}行,手机号：{mobile}属于新开卡用户，开卡中！</p>";
                                    logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                                    return;
                                    //}
                                }
                            }

                            else
                            {
                                tempmsg = $"<p class='error'>第{thenIndex}行获取会员信息失败：{mallcard.Message}！</p>";
                                logs.Add(new ChangeCardLevel() { CardName = cardName, MallID = mallid, Mobile = mobile, Result = tempmsg, ChangeUserName = operatingName, afterCardName = mallcard.Data.CardTitle, Index = thenIndex });
                            }
                        }
                        catch (Exception ex)
                        {
                            logs.Add(new ChangeCardLevel() { Result = ex.Message, CardName = cardName, MallID = mallid, Mobile = mobile, ChangeUserName = operatingName, Index = thenIndex });
                        }
                    }));
                }
                Task.WaitAll(allTask.ToArray());
                message.Append(string.Join("", logs.OrderBy(x => x.Index).Select(x => x.Result)));

            }
            else
            {
                message.Append("<p class='error'>获取商场卡集合失败！</p>");
            }
            if (logs.Count > 0)
            {
                Parallel.ForEach(logs, log =>
                {
                    log = DefaultVal<ChangeCardLevel>(log);
                });

                await changeCardLevel.InsertBatchAsync(logs);
            }
            return message.ToString();
        }
        private bool IsMobile(string value)
        {
            if (Regex.IsMatch(value, @"^1\d{10}$"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task<string> updateUserCard(MemberCardConfigResponse allcards, string mobile, string cardName, long mallid, int index)
        {
            var aftercard = allcards.Data.FirstOrDefault(x => x.Title == cardName);
            if (aftercard == null)
            {
                return $"<p class='error'>第{index}行未匹配到卡名称为{cardName}的卡等级！</p>";
            }
            var updateresult = await userclient.UpdateMallCardAsync(
                new UpdateMallCardRequest()
                {
                    Mobile = mobile,
                    MallID = mallid,
                    UpdateDic = new Dictionary<string, string>() { { "VipGrade", aftercard.Code } },
                    Updator=CurrentUser.UserName,
                    UpdterID=CurrentUser.UserId
                });
            if (updateresult.Code != 1)
            {
                return $"<p class='error'>第{index}行更新会员信息失败：{updateresult.Message}！</p>";
            }
            else
            {
                return $"<p>第{index}行,手机号：{mobile}更新会员信息成功！</p>";
            }
        }
    }
}
