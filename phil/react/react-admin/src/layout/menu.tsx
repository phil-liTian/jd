/*
 * @Author: phil
 * @Date: 2025-07-01 20:11:35
 */
import { Menu } from 'antd';
import { useCallback, useEffect, useState, type FC } from 'react';
import { useNavigate } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { CustomIcon } from './customIcon';

interface MenuProps {
  menuList?: any[];
}

const MenuComponent: FC<MenuProps> = props => {
  const { menuList } = props;
  const [showMenuList, setShowMenuList] = useState(menuList); // This state is not used in the current implementation, consider removing it if unnecessary.
  const { locale } = useSelector((state: any) => state.user);
  const navigate = useNavigate();

  const getTitle = useCallback(
    menu => {
      return (
        <span>
          <CustomIcon type={menu.icon} />
          <span>{menu.label[locale]}</span>
        </span>
      );
    },
    [locale],
  );

  const onMenuClick = path => {
    navigate(path);
  };

  useEffect(() => {
    const fn = list => {
      list?.forEach(menu => {
        menu.label = getTitle(menu);
        menu.key = menu.path || menu.code || '';
        menu.icon = '';
        if (menu.children?.length) {
          fn(menu.children);
        }
      });
    };
    fn(menuList);

    setShowMenuList(menuList);
  }, [menuList, locale, getTitle]);

  return (
    <Menu
      className="layout-page-sider-menu"
      mode="inline"
      items={showMenuList}
      onSelect={k => onMenuClick(k.key)}
    ></Menu>
  );
};

export default MenuComponent;
