let canvas, ctx;
let isDrawing = false;
let lastX = 0;
let lastY = 0;
let currentColor = '#000000';
let currentSize = 3;
let currentTool = 'pen';

window.initializeCanvas = (canvasElement) => {
    canvas = canvasElement;
    ctx = canvas.getContext('2d');
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    
    // Fill with white background
    ctx.fillStyle = '#FFFFFF';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
};

window.startDrawing = (x, y, color, size, tool) => {
    isDrawing = true;
    lastX = x;
    lastY = y;
    currentColor = color;
    currentSize = size;
    currentTool = tool;
};

window.draw = (x, y) => {
    if (!isDrawing) return;

    ctx.beginPath();
    ctx.moveTo(lastX, lastY);
    ctx.lineTo(x, y);
    
    if (currentTool === 'eraser') {
        ctx.strokeStyle = '#FFFFFF';
        ctx.lineWidth = currentSize * 3;
    } else {
        ctx.strokeStyle = currentColor;
        ctx.lineWidth = currentSize;
    }
    
    ctx.stroke();
    
    lastX = x;
    lastY = y;
};

window.startDrawingTouch = (clientX, clientY, color, size, tool) => {
    const rect = canvas.getBoundingClientRect();
    const x = clientX - rect.left;
    const y = clientY - rect.top;
    
    isDrawing = true;
    lastX = x;
    lastY = y;
    currentColor = color;
    currentSize = size;
    currentTool = tool;
};

window.drawTouch = (clientX, clientY) => {
    if (!isDrawing) return;
    
    const rect = canvas.getBoundingClientRect();
    const x = clientX - rect.left;
    const y = clientY - rect.top;
    
    ctx.beginPath();
    ctx.moveTo(lastX, lastY);
    ctx.lineTo(x, y);
    
    if (currentTool === 'eraser') {
        ctx.strokeStyle = '#FFFFFF';
        ctx.lineWidth = currentSize * 3;
    } else {
        ctx.strokeStyle = currentColor;
        ctx.lineWidth = currentSize;
    }
    
    ctx.stroke();
    
    lastX = x;
    lastY = y;
};

window.clearCanvas = () => {
    if (canvas && ctx) {
        ctx.fillStyle = '#FFFFFF';
        ctx.fillRect(0, 0, canvas.width, canvas.height);
    }
};

window.getCanvasDataUrl = () => {
    if (canvas) {
        return canvas.toDataURL('image/png');
    }
    return '';
};
