export default function tagFilter (tagRes, list){
  const {MemberTagList} = tagRes.d.data
  const MemberTagStrList = MemberTagList.map(n => n.TagName)
  function hasTag (configTags,userTags) {
    return !!configTags.find(n => userTags.includes(n))
  }
  return list?.filter(n => {
    const tag = n?.tag?  n.tag?.split(',') :  []
    return !tag?.length || hasTag(tag, MemberTagStrList)
  })
}
