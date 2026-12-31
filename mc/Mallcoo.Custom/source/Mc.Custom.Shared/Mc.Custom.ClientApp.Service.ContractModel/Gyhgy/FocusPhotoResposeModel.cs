using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.Gyhgy
{
    public class FocusPhotoResposeModel : ResponseModel<PhotoModel>
    {

    }

    public class PhotoModel
    {
        public string Title { get; set; }

        public string Photo { get; set; }
    }

    public class FocusPhotoRequestModel : RequestModel
    {
        public long MallID { get; set; }
    }
}
