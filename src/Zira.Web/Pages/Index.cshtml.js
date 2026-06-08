$(function () {
    $('body').addClass('fixed-footer');

    const workspaceEventSource = new EventSource('/api/workspaces/events');

    workspaceEventSource.addEventListener('Zira.Workspace.DynamicEvents.Created', function (e) {
        const data = JSON.parse(e.data);
        const id = `Workspace_${data.name}}`;
        $("#WorkspaceList").append(`
            <li id="${id}">${data.name}</li>
        `);
    });

    const createWorkspaceModal = new abp.ModalManager(abp.appPath + 'CreateWorkspaceModal');

    $('#AbpContentToolbar button[name=NewWorkspace]').click(function (e) {
        e.preventDefault();
        createWorkspaceModal.open();
    });
});