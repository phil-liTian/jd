using Mc.Custom.ClientApp.Repository.GHHL;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class GHHLService
    {
        public static MemberTypeUpRepo memberTypeUpRepo => RepositoryContainer.Resolve<MemberTypeUpRepo>();
        public async static Task<bool> CreateMemberTypeUp(ContractModel.GHHL.MemberTypeUpCreateRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.MallID, UID = request.UID });
            if (user.Code == 1)
            {
                var model = await memberTypeUpRepo.GetOneAsync(request.MallID, uid: request.UID, status: Enum.GHHL.MemberTypeUpStatus.WaitApprove);
                if (model == null)
                {
                    model = new MemberTypeUpModel();
                    model.UID = request.UID;
                    model.MallID = request.MallID;
                }
                model.Mobile = user.Data.Mobile;
                model.UserName = user.Data.UserName;
                model.CardNo = request.CardNO;
                model.Status = Enum.GHHL.MemberTypeUpStatus.WaitApprove;
                model.PosTicketPhoto = request.photos;
                if (model.ID > 0)
                {
                    var updateResult = await memberTypeUpRepo.UpdateAsync(model);
                    return true;

                }
                else
                {
                    await memberTypeUpRepo.AddAsync(model);
                    return true;
                }
            }
            return false;
        }
        public async static Task<bool> ApprovedMemberTypeUp(ContractModel.GHHL.MemberTypeUpApprovedRequest request)
        {

            var model = await memberTypeUpRepo.GetOneAsync(request.MallID, id: request.ID);
            if (model != null)
            {
                model.Status = (Enum.GHHL.MemberTypeUpStatus)request.Status;
                model.ApproverID = request.ApproverID;
                model.Approver = request.Approver;
                model.ApprovedTime = DateTime.Now;
                model.Remark = request.Remark;
                model.UnApprovedReason = request.UnApprovedReason;
                model.UpdateTime = DateTime.Now;
                var updateResult = await memberTypeUpRepo.UpdateAsync(model);
                return true;
            }
            return false;
        }

        public async static Task<ContractModel.GHHL.MemberTypeUpResponse> GetMemberTypeUpAsync(ContractModel.GHHL.MemberTypeUpRequest request)
        {
            Enum.GHHL.MemberTypeUpStatus? status = null;
            if (request.status.HasValue)
            {
                status = (Enum.GHHL.MemberTypeUpStatus)request.status;
            }
            var repoResult = await memberTypeUpRepo.GetOneAsync(request.MallID, id: request.ID, uid: request.UID, status: status);
            return new ContractModel.GHHL.MemberTypeUpResponse()
            {
                Data = Mc.Util.ModelConverter.ConvertObject<MemberTypeUpModel, ContractModel.GHHL.MemberTypeUpModel>(repoResult)
            };
        }
        public async static Task<ContractModel.GHHL.MemberTypeUpListResponse> GetMemberTypeUpListAsync(ContractModel.GHHL.MemberTypeUpListRequest request)
        {
            var repoResult = await memberTypeUpRepo.GetListAsync(request.MallID, (Enum.GHHL.MemberTypeUpStatus)request.Status, request.Mobile, request.PageIndex, request.PageSize);
            return new ContractModel.GHHL.MemberTypeUpListResponse()
            {
                Data = Mc.Util.ModelConverter.ConvertObject<List<MemberTypeUpModel>, List<ContractModel.GHHL.MemberTypeUpModel>>(repoResult)
            };
        }
    }
}
