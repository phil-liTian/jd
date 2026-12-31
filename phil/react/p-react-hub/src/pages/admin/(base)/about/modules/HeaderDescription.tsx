import type { CardInfo } from "./shared";

const HeaderDescription = (item: CardInfo) => {
  return (
    <ACard>
      <ADescriptions>
        {item.content.map((pkgInfo) => {
          return (
            <ADescriptions.Item key={pkgInfo.label} label={pkgInfo.label}>
              {pkgInfo.label || "暂无数据"}
              {/* {pkgInfo.render ? pkgInfo.render(pkgInfo) : pkgInfo.name} */}
            </ADescriptions.Item>
          );
        })}
      </ADescriptions>
    </ACard>
  );
};

export default HeaderDescription;
