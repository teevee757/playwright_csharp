// Advanced elements page logic

document.addEventListener('DOMContentLoaded', () => {
    setupShadowDOM();
    setupDynamicContent();
    setupDragAndDrop();
    setupFileUpload();
    setupRangeSlider();
    setupColorPicker();
    setupModal();
    setupAlerts();
    setupContextMenu();
});

// Shadow DOM
function setupShadowDOM() {
    const host = document.getElementById('shadow-host');
    const shadow = host.attachShadow({ mode: 'open' });
    
    shadow.innerHTML = `
        <style>
            .shadow-content {
                padding: 20px;
                background: #f0f0f0;
                border: 2px solid #3b82f6;
                border-radius: 8px;
            }
            button {
                background: #3b82f6;
                color: white;
                border: none;
                padding: 10px 20px;
                border-radius: 4px;
                cursor: pointer;
            }
        </style>
        <div class="shadow-content">
            <h3>Shadow DOM Content</h3>
            <p>This content is inside a Shadow DOM</p>
            <button id="shadow-button">Click Me (Shadow)</button>
            <p id="shadow-output"></p>
        </div>
    `;
    
    shadow.getElementById('shadow-button').addEventListener('click', () => {
        shadow.getElementById('shadow-output').textContent = 'Shadow button clicked!';
    });
}

// Dynamic content loading
function setupDynamicContent() {
    document.getElementById('load-content').addEventListener('click', async () => {
        const contentDiv = document.getElementById('dynamic-content');
        contentDiv.innerHTML = '<p>Loading...</p>';
        
        setTimeout(() => {
            contentDiv.innerHTML = `
                <div class="dynamic-item">
                    <h4>Dynamically Loaded Content</h4>
                    <p>This content was loaded after page load.</p>
                    <p>Timestamp: ${new Date().toLocaleString()}</p>
                </div>
            `;
        }, 500);
    });
}

// Drag and drop
function setupDragAndDrop() {
    const draggables = document.querySelectorAll('.draggable');
    const dropZone = document.getElementById('drag-target');
    
    draggables.forEach(draggable => {
        draggable.addEventListener('dragstart', (e) => {
            e.dataTransfer.setData('text/plain', e.target.dataset.id);
            e.target.style.opacity = '0.5';
        });
        
        draggable.addEventListener('dragend', (e) => {
            e.target.style.opacity = '1';
        });
    });
    
    dropZone.addEventListener('dragover', (e) => {
        e.preventDefault();
        dropZone.style.background = '#e0f2fe';
    });
    
    dropZone.addEventListener('dragleave', () => {
        dropZone.style.background = '';
    });
    
    dropZone.addEventListener('drop', (e) => {
        e.preventDefault();
        dropZone.style.background = '';
        
        const id = e.dataTransfer.getData('text/plain');
        const draggable = document.querySelector(`[data-id="${id}"]`);
        
        if (draggable) {
            dropZone.appendChild(draggable);
            if (dropZone.querySelector('p')) {
                dropZone.querySelector('p').remove();
            }
        }
    });
}

// File upload
function setupFileUpload() {
    document.getElementById('file-upload').addEventListener('change', (e) => {
        const file = e.target.files[0];
        const fileNameDisplay = document.getElementById('file-name');
        
        if (file) {
            fileNameDisplay.textContent = `Selected: ${file.name} (${(file.size / 1024).toFixed(2)} KB)`;
        } else {
            fileNameDisplay.textContent = '';
        }
    });
}

// Range slider
function setupRangeSlider() {
    const slider = document.getElementById('range-slider');
    const valueDisplay = document.getElementById('range-value');
    
    slider.addEventListener('input', (e) => {
        valueDisplay.textContent = e.target.value;
    });
}

// Color picker
function setupColorPicker() {
    const colorPicker = document.getElementById('color-picker');
    const colorValue = document.getElementById('color-value');
    
    colorPicker.addEventListener('input', (e) => {
        colorValue.textContent = e.target.value;
        colorValue.style.color = e.target.value;
    });
}

// Modal dialog
function setupModal() {
    const modal = document.getElementById('modal');
    const openBtn = document.getElementById('open-modal');
    const closeBtn = document.querySelector('.modal-close');
    const confirmBtn = document.getElementById('modal-confirm');
    const cancelBtn = document.getElementById('modal-cancel');
    
    openBtn.addEventListener('click', () => {
        modal.style.display = 'flex';
    });
    
    closeBtn.addEventListener('click', () => {
        modal.style.display = 'none';
    });
    
    confirmBtn.addEventListener('click', () => {
        alert('Modal confirmed!');
        modal.style.display = 'none';
    });
    
    cancelBtn.addEventListener('click', () => {
        modal.style.display = 'none';
    });
    
    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.style.display = 'none';
        }
    });
}

// Alert messages
function setupAlerts() {
    const resultDisplay = document.getElementById('alert-result');
    
    document.getElementById('show-alert').addEventListener('click', () => {
        alert('This is an alert dialog!');
        resultDisplay.textContent = 'Alert shown';
    });
    
    document.getElementById('show-confirm').addEventListener('click', () => {
        const result = confirm('Do you confirm this action?');
        resultDisplay.textContent = `Confirm result: ${result}`;
    });
    
    document.getElementById('show-prompt').addEventListener('click', () => {
        const result = prompt('Enter your name:');
        resultDisplay.textContent = result ? `You entered: ${result}` : 'Prompt cancelled';
    });
}

// Context menu
function setupContextMenu() {
    const contextArea = document.getElementById('context-area');
    const contextMenu = document.getElementById('context-menu');
    
    contextArea.addEventListener('contextmenu', (e) => {
        e.preventDefault();
        
        contextMenu.style.display = 'block';
        contextMenu.style.left = `${e.pageX}px`;
        contextMenu.style.top = `${e.pageY}px`;
    });
    
    document.addEventListener('click', () => {
        contextMenu.style.display = 'none';
    });
    
    contextMenu.querySelectorAll('li').forEach(item => {
        item.addEventListener('click', (e) => {
            const action = e.target.dataset.action;
            alert(`Context menu action: ${action}`);
        });
    });
}
