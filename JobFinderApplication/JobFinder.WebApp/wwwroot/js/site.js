const TOAST_MESSAGE_TYPE = {
    SUCCESS: 'success',
    ERROR: 'error', 
    INFO: 'info',
    WARNING: 'warning'
}

const showToastMessage = (message, type) => {
    let bgColor = "green";
    switch (type) {
        case TOAST_MESSAGE_TYPE.SUCCESS: 
            bgColor = "green";
            break;
        case TOAST_MESSAGE_TYPE.ERROR:
            bgColor = "red";
            break;
        case TOAST_MESSAGE_TYPE.INFO:
            bgColor = "blue";
            break;
        default:
            bgColor = "#f39c12 ";
            break;
    }

    Toastify({
        text: message,
        duration: 2000,
        style: {
            background: bgColor
        }
    }).showToast();
}

const getAndDisplayMessage = () => {
    if (infoMessage) {
        showToastMessage(infoMessage, TOAST_MESSAGE_TYPE.INFO);
    } else if (successMessage) {
        showToastMessage(successMessage, TOAST_MESSAGE_TYPE.SUCCESS);
    } else if (errorMessage) {
        showToastMessage(errorMessage, TOAST_MESSAGE_TYPE.ERROR);
    } else if (warningMessage) {
        showToastMessage(warningMessage, TOAST_MESSAGE_TYPE.WARNING);
    }
}

getAndDisplayMessage();