import os
from flask import Flask, request, redirect, url_for, render_template, flash, send_from_directory
from werkzeug.utils import secure_filename

UPLOAD_FOLDER = 'uploads'
ALLOWED_EXTENSIONS = {'png', 'jpg', 'jpeg', 'gif', 'mp4', 'mov', 'avi', 'mkv'}

app = Flask(__name__)
app.config['UPLOAD_FOLDER'] = UPLOAD_FOLDER
app.config['SECRET_KEY'] = 'super secret key' # Important for flashing messages
app.config['MAX_CONTENT_LENGTH'] = 100 * 1024 * 1024  # 100 MB max upload size

# Function to check allowed file extensions
def allowed_file(filename):
    return '.' in filename and            filename.rsplit('.', 1)[1].lower() in ALLOWED_EXTENSIONS

# Create upload folder if it doesn't exist
if not os.path.exists(UPLOAD_FOLDER):
    os.makedirs(UPLOAD_FOLDER)

@app.route('/')
def index():
    return render_template('index.html')

@app.route('/upload', methods=['POST'])
def upload_file():
    if request.method == 'POST':
        # Check if the post request has the file part
        if 'file' not in request.files:
            flash('No file part', 'error')
            return redirect(request.url)
        file = request.files['file']
        # If the user does not select a file, the browser submits an
        # empty file without a filename.
        if file.filename == '':
            flash('No selected file', 'error')
            return redirect(request.url)

        new_filename_input = request.form.get('filename')
        if not new_filename_input:
            flash('No new filename provided', 'error')
            return redirect(url_for('index'))

        if file and allowed_file(file.filename): # Check original file for allowed extension
            # Secure the new filename provided by the user
            # We still use secure_filename on the input to prevent directory traversal,
            # but we also need to ensure it has an extension.
            filename = secure_filename(new_filename_input)

            # Ensure the new filename also has an allowed extension
            if not allowed_file(filename):
                # Try to append the original extension if the new one is bad or missing
                original_ext = file.filename.rsplit('.', 1)[1].lower()
                if '.' not in filename: # if no extension in new name
                    filename = f"{filename}.{original_ext}"
                else: # if new name has an extension, but it's not allowed
                    base_name = filename.rsplit('.', 1)[0]
                    filename = f"{base_name}.{original_ext}"
                
                # Re-check if the modified filename is now allowed
                if not allowed_file(filename):
                    flash(f"Invalid file type in new filename. Allowed: {', '.join(ALLOWED_EXTENSIONS)}", 'error')
                    return redirect(url_for('index'))


            file_path = os.path.join(app.config['UPLOAD_FOLDER'], filename)
            
            # Check for existing file
            if os.path.exists(file_path):
                flash(f"File with name '{filename}' already exists. Please choose a different name.", 'error')
                return redirect(url_for('index'))

            try:
                file.save(file_path)
                flash(f"File '{filename}' uploaded successfully!", 'success')
            except Exception as e:
                flash(f"An error occurred: {str(e)}", 'error')
            
            return redirect(url_for('index'))
        else:
            flash(f"File type not allowed. Allowed: {', '.join(ALLOWED_EXTENSIONS)}", 'error')
            return redirect(url_for('index'))

    return redirect(url_for('index'))

# Route to serve uploaded files (optional, for testing)
@app.route('/uploads/<filename>')
def uploaded_file(filename):
    return send_from_directory(app.config['UPLOAD_FOLDER'], filename)

if __name__ == '__main__':
    app.run(debug=True)
