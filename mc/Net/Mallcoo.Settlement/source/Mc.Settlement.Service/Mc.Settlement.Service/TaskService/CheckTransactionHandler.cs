using Mc.Settlement.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.TaskService
{
    public class CheckTransactionHandler : Handle
    {
        private CheckTransactionService _checkTransactionService;
        public CheckTransactionHandler(CheckTransactionService checkTransactionService)
        {
            _checkTransactionService = checkTransactionService;
        }



        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            _checkTransactionService.CheckTransaction().Wait();
            //CRMSyncService.MallCardUpdateJob().Wait();
        }
        protected override Action StopCheckAction
        {
            get { return StopCheckJob; }
        }


        private void StopCheckJob()
        {
            //CRMSyncService.CheckTransaction().Wait();
        }
    }
}
