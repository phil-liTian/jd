/*
 * @Author: phil
 * @Date: 2025-06-20 13:39:15
 */
import { type FC } from 'react';
import { ConfigProvider } from 'antd';
import { IntlProvider } from 'react-intl';
import { useLocale, useAntdLocale } from '@h/useLocale';
import { HistoryRouter } from './routes/history';
import RenderRouter from './routes';
import { useSelector } from 'react-redux';
import { localeConfig } from './locales';

const App: FC = () => {
  useLocale();
  const antdLocale = useAntdLocale();
  const { locale } = useSelector((state: any) => state.user);

  return (
    <ConfigProvider locale={antdLocale} componentSize="middle">
      <IntlProvider locale={locale.split('_')[0]} messages={localeConfig[locale]}>
        <HistoryRouter>
          <RenderRouter />
        </HistoryRouter>
      </IntlProvider>
    </ConfigProvider>
  );
};

export default App;
