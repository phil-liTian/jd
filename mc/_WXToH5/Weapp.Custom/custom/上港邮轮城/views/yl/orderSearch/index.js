const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    data: {
      height: `${getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - 122}px`,
      userInfo: {},
      avater: '', // 头像
      mobile: '',
      userName: '',
      cardNo: '',
      cardType: '',
      certificateVal: '',
      certificateList: [
        {
          value: 14,
          label: '护照',
        },
        {
          value: 24,
          label: '港澳同胞回乡证',
        },
        {
          value: 16,
          label: '台湾居民来往大陆通行证',
        },
        {
          value: 10,
          label: '身份证',
        },
        {
          value: 23,
          label: '往来港澳通行证',
        },
        {
          value: 15,
          label: '往来台湾通行证',
        },
      ],
      stShipCode: '',
      linerNameList: [],
      stDate: '',
      flightList: [],
      stIeFlag: 2,
      radioList: [
        {
          value: 2,
          label: '登船',
        },
        {
          value: 1,
          label: '离船',
        },
      ],
      showPicker: true,
      pickerTitle: '',
      pickerList: [],
      currentPicker: 0,
      pickerValue: [[0], [0], [0]],
      // pickerValue: [0],
      moreData: false, // 是否多条数据
      isChecked: false,
      showModal: false,
      agreementTxt: `<section data-role="paragraph" class="_135editor">
      <p style="text-align:center;" align="center">
        <strong><span style=";font-size:19px;font-family:Calibri;"><span style="font-family:宋体;" >会员船票查询系统隐私政策</span></span></strong>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Calibri;">&nbsp;</span>
      </p>
      <p style="margin-bottom:10px;background:#ffffff;text-align:left;" align="left">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">您在使用我们提供的服务时，应仔细阅读并确认您已充分理解本隐私政策</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">(</span><span style="font-family:宋体;">特别是采用加粗、斜体、下划线等方式提示您注意的内容</span><span style="font-family:Arial;">)</span></span></strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">，并作出您认为适当的选择。当您通过服务页面点击确认或以其他方式</span><span style="font-family:Arial;">(</span><span style="font-family:宋体;">包括但不限于浏览或以任何方式使用任何一项服务的</span><span style="font-family:Arial;">)</span><span style="font-family:宋体;">接受本隐私政策的，即代表</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">您同意我们按照本隐私政策处理来自于您或关于您的信息</span></span></strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">。如果您不同意本隐私政策的任何内容或无法准确理解相关条款，请您不要使用服务或进行任何后续操作。</span></span>
      </p>
      <p style="margin-bottom:10px;margin-left:0;text-indent:0;background:#ffffff;text-align:left;" align="left">
        <span style="font-size:14px;font-family:Arial;">1.&nbsp;</span><strong><span style=";font-size:14px;font-family:Calibri;"><span style="font-family:宋体;">关于我们</span></span></strong>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">上海港国际客运中心开发有限公司将作为个人信息处理者，负责您通过我们的</span></span><span style=";color:#000000;font-size:14px;font-family:Arial;"><span style="font-family:宋体;">程序</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">和其他服务过程中提供的个人信息的处理，包括收集、存储、使用、加工、传输、提供、公开、删除等。</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们对您提供给我们的个人信息负责，并仅会基于适用法律允许的事由处理您的个人信息。</span></span></strong>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Calibri;">&nbsp;</span>
      </p>
      <p style="margin-bottom:10px;margin-left:0;text-indent:0;background:#ffffff;text-align:left;" align="left">
        <span style="font-size:14px;font-family:Arial;">2.&nbsp;</span><strong><span style=";font-size:14px;font-family:Calibri;"><span style="font-family:宋体;">我们如何收集、使用您的个人信息</span></span></strong>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">2</span></span><span style=";color:#000000;font-size:14px;font-family:Arial;">.1 </span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们遵循合法、正当、必要、诚信、公开透明、保证质量的原则，在本隐私政策所述目的、方式和范围内收集、使用您的个人信息，包括但不限于您主动向我们提供的个人信息、您使用我们服务过程中产生或留存的个人信息以及经您授权或法律法规允许我们从第三方处收集获取的您的个人信息。如我们要收集本隐私政策未载明的您的其他个人信息，或者将您的个人信息用于本隐私政策未载明的用途，或者将基于特定目的收集而来的信息用于其他目的，我们将以合理的方式向您告知，并在收集使用前征得您的同意或确保属于法律法规规定的无需获得同意的其他情形。</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">如我们收集的信息中包含您的任何敏感个人信息，我们将根据法律法规的要求取得您的单独同意或满足法律法规规定的其他合法性基础。</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">就本隐私政策而言，敏感个人信息是指一旦泄露或者非法使用，容易导致您的人格尊严受到侵害或者人身、财产安全受到危害的个人信息，包括生物识别、宗教信仰、特定身份、医疗健康、金融账户、行踪轨迹等信息，以及不满十四周岁未成年人的个人信息。</span></span></strong>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">请您注意，如果您提供的是非您本人的个人信息，请您确保已取得相关主体对本隐私政策以及由您向我们提供其个人信息的明确同意。我们可能会要求您提供您被委托并授权代表另一人</span><span style="font-family:Arial;">(</span><span style="font-family:宋体;">或多人</span><span style="font-family:Arial;">)</span><span style="font-family:宋体;">行使权利的证据。</span></span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:Arial;">&nbsp;</span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">2</span></span><span style=";color:#000000;font-size:14px;font-family:Arial;">.2 </span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">在您使用我们提供的服务的过程中，我们会按照如下方式收集您的个人信息用以向您提供服务、优化我们的服务以及保障您的账户安全。同时，为给您带来更好的产品和服务体验，我们会遵循</span><span style="font-family:宋体;">“合理、相关、必要”原则定期对我们收集的您的个人信息进行审核和评估，并对现有功能和服务进行优化：</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">当您通过我们的小程序注册、登录会员船票查询系统账户，为方便您登陆会员船票查询系统账户并使用我们的服务，我们可能会收集</span></span><strong><span style=";color:#000000;font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">您的手机号码、护照信息、身份证号码、性别</span></span></strong><span style=";color:#000000;font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">以及在小程序所在平台注册的公开信息</span><span style="font-family:Arial;">(</span><span style="font-family:宋体;">包括您在微信平台注册的昵称、头像图片、地区及性别以及您在登陆页面上授权的其他信息</span><span style="font-family:Arial;">)</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">，具体以您在小程序所在平台实际注册的信息以及您届时在相应页面上授权的范围为准。</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">尽管您无需提供任何个人信息注册或登录即可访问我们的小程序，但是如果您选择不注册、登录或者不提供特定部分个人信息，您可能无法完全访问或使用我们的小程序和服务中提供的所有功能和产品，但不影响您使用其他功能或产品。</span></span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:Arial;">&nbsp;</span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:Arial;">2</span></span><span style=";color:#000000;font-size:14px;background:#ffff00;background:#ffff00;font-family:Arial;">.3<span style="font-family:宋体;">我们可能会与下列接收方共享您的个人信息：</span></span>
      </p>
      <p>
        <strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">法律或政府部门及执法机构</span><span style="font-family:Arial;">:</span></span></strong><span style=";color:#000000;font-size:14px;font-family:宋体;">&nbsp;<span style="font-family:宋体;">根据适用法律要求，我们可能需要共享您的个人信息；也可能根据包括</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">边检、</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">海关、</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">公安、</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">港口、卫生等政府部门的要求，向其共享您的个人信息。执法机构或法院也可能会要求访问个人信息，包括与犯罪调查相关的情形，或其他司法程序所要求的披露。</span></span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:Arial;">2.4 </span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">个人信息的转让：</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们不会将您的个人信息转让给任何公司、组织和个人，除非我们获得您的明确同意或基于法定事由</span></span></strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">。如发生涉及我们或我们关联公司的合并、收购、重组、破产清算等类似交易，且会导致您的个人信息的转让，我们将要求接收方继续受本隐私政策约束，或重新取得您的同意。</span></span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">2</span></span><span style=";color:#000000;font-size:14px;font-family:Arial;">.5 </span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">个人信息的公开披露：</span></span><strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们不会公开披露您的个人信息，除非我们获得您的明确同意，或基于法律、法规、司法、政府主管部门强制性的行政执法要求</span></span></strong><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">，且该等情形下的公开披露也仅限于您同意或相关规定所要求的范围和方式。</span></span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p>
        <span style=";color:#000000;font-size:14px;font-family:Arial;">2.6</span><span style=";color:#000000;font-size:14px;font-family:宋体;">&nbsp;<span style="font-family:宋体;">在以下情形中，我们也会共享、转让或公开披露您的个人信息，但请您充分知晓，这些共享、转让或公开披露无需征得您的授权同意：</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">a)</span><span style="font-family:宋体;">与我们履行法律法规规定的义务相关的；</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">b)</span><span style="font-family:宋体;">与国家安全、国防安全直接相关的；</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">c)</span><span style="font-family:宋体;">与公共安全、公共卫生、重大公共利益直接相关的；</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">d)</span><span style="font-family:宋体;">与犯罪侦察、起诉、审判和判决执行等直接相关的；</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">e)</span><span style="font-family:宋体;">出于维护您或其他个人的生命、财产等重大合法权益但又很难得到您本人同意的；</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">f)</span><span style="font-family:宋体;">您自行向社会公众公开的个人信息；或者</span></span>
      </p>
      <p style="text-indent:28px">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">g)</span><span style="font-family:宋体;">从合法公开披露的信息中收集到您的个人信息的，如合法的新闻报道、政府信息公开等渠道。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Calibri;">&nbsp;</span>
      </p>
      <p style="margin-bottom:10px;margin-left:0;text-indent:0;background:#ffffff;text-align:left;" align="left">
        <span style="font-size:14px;font-family:Arial;">3.&nbsp;</span><strong><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们如何存储和保护您的个人信息</span></span></strong>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Arial;">3.1</span><span style=";font-size:14px;font-family:宋体;">&nbsp;<span style="font-family:宋体;">存储地点</span></span><span style=";font-size:14px;font-family:Calibri;"><span style="font-family:宋体;">：</span></span><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们将严格按照适用法律的规定存储您的个人信息并依法对这些信息进行严格保密。一般情形下，我们将在中华人民共和国境内收集到的您的个人信息存储于中华人民共和国境内，并依法对这些信息进行严格保密。如部分产品或服务项下涉及跨境业务，我们需要向境外机构传输境内收集的个人信息的，我们会按照法律、行政法规和相关监管部门的规定执行，向您告知出境的目的、涉及的个人信息类型、接收方的身份和数据安全能力及可能存在的安全风险且征得您的同意，并通过签订协议、监督核查、安全审计等措施明确各方义务和责任，要求境外机构为所获得的个人信息保密。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Arial;">3.2</span><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">存储期限</span></span><span style=";font-size:14px;font-family:Calibri;"><span style="font-family:宋体;">：</span></span><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;" mark-selection="">一般而言，我们仅为实现收集目的所必需的最短时间保留您的个人信息。除非法律有强制的存留要求或您另行授权同意，在超出必要保存期限后，我们会将您的个人信息删除或匿名化。如果我们终止服务或者运营，我们会提前向您通知，并在终止服务或运营后对您的个人信息进行删除或匿名化处理，但国家法律法规、规章、规范性文件或政府的政策、命令等另有要求或为履行我们的合规义务而保留您的个人信息的除外。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:Calibri;">&nbsp;</span>
      </p>
      <p style="margin-bottom:10px;margin-left:0;text-indent:0;background:#ffffff;text-align:left;" align="left">
        <span style="font-size:14px;font-family:Arial;">4.&nbsp;</span><strong><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">隐私政策的修订及更新</span></span></strong>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">您知悉并同意，我们保留随时修订本隐私政策的权利。当本隐私政策发生变化时，我们将及时更新本隐私政策并采取如下任何一种方式及时通知您：</span><span style="font-family:Calibri;">(i)</span><span style="font-family:宋体;">在您通过小程序登录或使用我们服务时进行弹窗或公告提醒；</span><span style="font-family:Calibri;">(ii)</span><span style="font-family:宋体;">在您使用我们服务时向您推送短消息通知、电子邮件等；</span><span style="font-family:Calibri;">(iii)</span><span style="font-family:宋体;">在我们官网进行公告。通常情况下，本隐私政策的更新版本自公布之日起生效。如上述修改涉及我们收集或使用您信息的目的、方式、范围等发生重大变化，我们会获得您的重新授权，本隐私政策的更新版本自您点击同意后生效。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">请您仔细阅读变更后的本隐私政策内容。如您不同意经变更后的本隐私政策，或对本隐私政策修改、更新的内容有异议，您可以选择停止使用或者注销账户。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p style="margin-bottom:10px;margin-left:0;text-indent:0;background:#ffffff;text-align:left;" align="left">
        <span style="font-size:14px;font-family:Arial;">5.&nbsp;</span><strong><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">联系我们</span></span></strong>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">如您对本隐私政策存在任何疑问，或任何相关的投诉、意见，</span></span><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">您可以拨打</span></span><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:Calibri;">021-61819900</span></span><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">与我们取得联系，或者您可以将您的问题发送至</span></span><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:Calibri;">&nbsp;</span><a href="mailto:sgylcsevice@shgk.com.cn"><span style="text-decoration:underline;"><span style=";color:#000000;text-underline:single;font-family:宋体;"><span style="font-family:Arial;">sgylcsevice@shgk.com.cn</span></span></span></a><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:Calibri;">&nbsp;</span><span style=";font-size:14px;background:#ffff00;background:#ffff00;font-family:宋体;"><span style="font-family:宋体;">。</span></span><span style=";font-size:14px;font-family:宋体;"><span style="font-family:宋体;">我们将尽快审核您咨询的问题，并在验证您的用户身份后的十五个工作日内或法律法规规定期限内予以回复。</span></span>
      </p>
      <p>
        <span style=";font-size:14px;font-family:宋体;">&nbsp;</span>
      </p>
      <p style="text-align:right;" align="right">
        <span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:宋体;">上海港国际客运中心开发有限公司</span></span>
      </p>
      <p style="text-align:right;" align="right">
        <span style=";color:#000000;font-size:14px;font-family:Arial;"><span style="font-family:宋体;">更新于：</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">2</span></span><span style=";color:#000000;font-size:14px;font-family:Arial;">023<span style="font-family:宋体;">年</span></span><span style=";color:#000000;font-size:14px;font-family:宋体;"><span style="font-family:Arial;">6</span><span style="font-family:宋体;">月</span></span>
      </p>
      <p>
        <br/>
      </p>
    </section>`,
      toastMessage: {
        isShow: false,
        message: '没有近3天可查询的邮轮信息',
      },
    },
    onLoad () {
      this.getUserInfo()
    },
    // 获取用户信息
    getUserInfo () {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/BWTST/GetUserAndSteamer`, postData, {
        successCallback: (res) => {
          console.log(res)
          if (res.d.data) {
            let list = res.d.data
            let reg = /(\d{3})\d{4}(\d{4})/
            this.setData({
              mobile: list.mobile.replace(reg, '$1****$2'),
              avater: getApp().globalData.domain_dynamicImagePath + list.avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/').replace(/mc/g, 'mc/'),
              userInfo: list,
              flightList: list.voyageList,
              linerNameList: list.shipCodeList,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    // 登船/离船
    bindRadio (e) {
      this.setData({
        stIeFlag: e.currentTarget.dataset.value,
      })
    },

    // 底部弹窗下拉选择框
    showPicker (e) {
      // console.log(e, list, this.data.pickerValue, '底部弹窗下拉选择框')
      let { title, list, index } = e.currentTarget.dataset
      if (!list) {
        this.setData({
          'toastMessage.isShow': true
        })
        setTimeout(() => {
          this.setData({
            'toastMessage.isShow': false
          })
        }, 2000);
      } else {
        this.setData({
          showPicker: false,
          pickerTitle: title,
          pickerList: list,
          // pickerValue: [0],
          currentPicker: index,
        })
      }
    },
    
    // 下拉选择框确认值
    pickerConfirm (e) {
      let { current, title, value } = e.detail
      let newArr = this.data.pickerValue
      console.log('e.detail.title', newArr, current, title, value)
      if(title) newArr[current] = value
      
      if (title === '选择证件信息') {
        this.setData({
          certificateVal: this.data.certificateList[value].label,
          cardNo: '',
          cardType: this.data.certificateList[value].value,
        })
      } else if (title === '选择邮轮名称') {
        this.setData({
          stShipCode: this.data.linerNameList[value],
        })
      } else if (title === '选择航次') {
        this.setData({
          stDate: this.data.flightList[value],
        })
      }
      this.setData({
        pickerValue: newArr,
        showPicker: true,
      })
      console.log('picker value:', e.detail, newArr, this.data.pickerValue)
    },

    // 查询
    searchBtn () {
      let { cardNo, cardType, stDate, stIeFlag, stShipCode, userName } =  this.data
      let postData = {
        // MallID: getApp().globalData.mallId,
        MallID: 11949,
        cardNo,
        cardType,
        voyage: stDate,
        stIeFlag,
        stShipCode,
        userName,
      }
      common.invokeAPI(`${this.domain}api/customv3/BWTST/GetUserTicket`, postData, {
        successCallback: (res) => {
          // console.log(res, this.data.certificateList, '付款就撒了发sa')
          if (res.d.bizCode === 1) {
            let dataList = res.d.data
            let cardType = ''
            this.data.certificateList.forEach(item => {
              if (item.value === +dataList.cardType) {
                cardType = item.label
              }
            })
            dataList.certificateType = cardType
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/sgylc/ylOrderDetail?detailInfo=${JSON.stringify(dataList)}`
            // console.log('kdfsf', this.data, postData, url)
            common.goRoutePage(url)
          } else if (res.d.bizCode === -3) {
            this.setData({
              moreData: true,
            })
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.d.msg,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
      
    },
    preventTouchMove () {
      return
    },
    // 勾选协议
    radioChange () {
      let checked = this.data.isChecked
      console.log('checked勾选协议', checked)
      this.setData({
        isChecked: !checked,
      })
    },
     // 打开协议--底部弹窗
     openAgreement () {
      this.setData({
        showModal: true,
      })
    },

    // 关闭底部弹窗
    hideModal () {
      this.setData({
        showModal: false,
      })
    },

    // 重新查询
    requeryBtn () {
      this.setData({
        moreData: false,
      })
    },
  })
) 