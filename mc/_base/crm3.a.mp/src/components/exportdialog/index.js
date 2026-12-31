import ExportDialogVue from './exportdialog';
const ExportDialog = {};

ExportDialog.install = function (Vue, options) {
    const ExportInstance = Vue.extend(ExportDialogVue);

    let currentExport;
    const initInstance = () => {
        currentExport = new ExportInstance();
        let exportEl = currentExport.$mount().$el;
        document.body.appendChild(exportEl);
    }

    Vue.prototype.$showExport = {
        show(options) {
            if (!currentExport) {
                initInstance();
            }
            if (typeof options === 'object') {
                Object.assign(currentExport, options);
            }
            return currentExport.showExportDialog().then((res) => {
                currentExport = null;
                return Promise.resolve(res);
            }).catch((res) => {
                currentExport = null;
                return '';
            })
        }
    }
}

export default ExportDialog;