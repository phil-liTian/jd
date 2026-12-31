/*
 * @Author: phil
 * @Date: 2025-12-31 20:41:07
 */
import { TypingAnimation } from "@ca/TypingAnimation";
import HeaderDescription from "./modules/HeaderDescription";
import type { PkgVersionInfo } from "./modules/shared";

const TagItem = ({ name }: PkgVersionInfo) => <ATag>{name}</ATag>;

function useGetCardInfo() {
  const { t } = useTranslation();

  const packageInfo: PkgVersionInfo[] = [
    {
      label: t("route.about.projectInfo.version"),
      name: t(""),
      render: TagItem,
    },
  ];

  return [
    {
      content: packageInfo,
      title: t("page.about.projectInfo.title"),
    },
  ];
}

export const About = () => {
  const { t } = useTranslation();
  const cardInfo = useGetCardInfo();
  console.log("cardInfo", cardInfo);

  return (
    <ACard>
      <TypingAnimation>{t("page.about.introduction")}</TypingAnimation>
      {cardInfo.map(HeaderDescription)}
    </ACard>
  );
};

export default About;
