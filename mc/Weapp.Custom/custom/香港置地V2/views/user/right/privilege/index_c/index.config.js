// 会员权益页固定素材与页面专属卡级文案。

export const PRIVILEGE_IMAGES = {
  defaultRight: 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png',
  guestAvatar: 'https://i1.mallcoo.cn/sp_mall/88e7p41e-572c-448c-8b85-f48396214c70.png',
  rightsEmpty: 'https://i1.mallcoo.cn/sp_mall/89e4tcd8-cd48-41f4-ae0d-e05b6ce22e40.png',
}

export const MEMBER_TIER_INFO = {
  1: { name: '尚', levelLabel: '等级一' },
  2: { name: '臻', levelLabel: '等级二' },
  3: { name: '臻+', levelLabel: '等级三' },
  4: { name: '誉', levelLabel: '等级四' },
  5: { name: '瑞', levelLabel: '等级五' },
  6: { name: '缙', levelLabel: '等级六' },
  7: { name: '隽', levelLabel: '等级七' },
}

// 会员卡片右下角的进度文案（{amount} 金额 / {level} 卡级名由页面替换）
export const PRIVILEGE_TEXTS = {
  // 第一行：本年度已消费金额，升级 / 保级共用
  consumedTip: '您本年度已消费{amount}元',
  // 有下一级：第二行提示升级差额
  upgradeTip: '再消费{amount}元升级到{level}',
  // 最高等级且未保级：第二行提示保级差额
  keepTip: '本年度再消费{amount}元即可保级当前等级',
  // 最高等级且已保级：第二行提示继续尊享（{level} 为带「会员」后缀的卡名）
  topKeepTip: '请继续尊享{level}权益',
}
