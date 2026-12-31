using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.WebAPP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.WebAPP.Service
{
    public class TestService
    {
        private TestRepo TestRepo
        {
            get { return RepositoryContainer.Resolve<TestRepo>(); }
        }

        /// <summary>
        /// 获取Test数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TestResponse> GetTest(TestRequest request)
        {
            TestResponse response = new TestResponse();
            if (request == null || request.ID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            response.Data = await TestRepo.GeyByID(request.ID);
            return response;
        }
    }
}
