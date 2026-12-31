using System;
using System.Collections.Generic;
using System.Text;
using Mallcoo.AppStore.Entity;

namespace Mallcoo.AppStore.ClientAPI.Repository
{
	public class  BasicConfigRepository: SP_AppStoreBaseRepository_Mongo<BasicConfig, string>
	{
		public BasicConfigRepository(SP_AppStoreBaseRepositoryModel model) : base(model)
		{

		}
	}
}
