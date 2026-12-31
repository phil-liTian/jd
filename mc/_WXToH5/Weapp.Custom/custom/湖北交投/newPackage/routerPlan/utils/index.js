

export const formatEditorImg = (text) => {
  return text.replace(/style="/, '')
    .replace(/\<img/gi, '<img style="width: 80%"')
}

// /(<img[^>])\sstyle="[^"]width:\s[^;];?[^"]"/g

// const mr = '<p>三峡千古情景区完全打破公园、演出的界限，形成旅游休闲度假一站式全新体验。三国街、诗田街、峡江街、花街、市井街、风情街、波西米亚街等街衢纵横，穿越街、千古情广场、魔法怪街、精灵谷等一步一景，仿佛走进三峡秘境，邂逅一段奇妙的荆楚风情。</p><p text-align: center;"><br></p><p>一次长江文明的探秘之旅，一部荆楚大地的文化传奇，一首三峡儿女献给世界的壮丽史诗！绚丽的光影、百变的舞台、身临其境的交互式体验。</p><p><img style="width: 80%" src="https://i1.chudy.cn/sp_mall/8a0cy7f6-9164-49a7-b964-98de634199cd.png" alt="" data-href="" style="width: 377.00px;height: 195.64px;"/></p><p>观众如同乘坐着时光机，穿梭在漫漫的岁月长河中，大禹开江的浩浩荡荡、楚风国韵的瑰丽浪漫、血战长坂的三国雄风、昭君出塞的家国大爱、高峡出平湖的时代壮举……通过一幕幕古今史画，还原出国人心之向往的三峡、惊采绝艳的楚风。</p><p><img style="width: 80%" src="https://i1.chudy.cn/sp_mall/870ey2f7-dabb-4e46-958f-60ec5682b26c.png" alt="" data-href="" style="width: 408.00px;height: 276.17px;"/></p><p><img style="width: 80%" src="https://i1.chudy.cn/sp_mall/8f03yeae-7327-4cff-8770-764d2b92838f.png" alt="" data-href="" style=""/></p>'