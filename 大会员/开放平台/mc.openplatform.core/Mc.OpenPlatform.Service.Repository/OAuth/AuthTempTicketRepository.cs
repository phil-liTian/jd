using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.Service.Repository.OAuth
{
    public class AuthTempTicketRepository : Ext_OpenPlatformBaseRepositoryAsync_Mongo<OAuthTempTicket, string>
    {
    }
}