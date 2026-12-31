
var sessionId;
function getSessionId(){
  if(!sessionId){
    const common = require("../../utils/common");
    sessionId = common.Guid.newGuid().toString("N");
  }
  return sessionId;
}

module.exports={
  getSessionId:getSessionId
};