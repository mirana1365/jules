# Simple File Uploader

This is a simple web application built with Flask that allows users to upload image and video files. Users can specify a custom filename for their uploads.

## Features

- Upload images and videos.
- Specify a custom filename for uploaded files.
- Files are saved in an `uploads` directory in the project root.
- Basic validation for file types and filenames.
- User feedback for successful uploads or errors.

## Supported File Types

- Images: `png`, `jpg`, `jpeg`, `gif`
- Videos: `mp4`, `mov`, `avi`, `mkv`

## Setup and Installation

1.  **Clone the repository (if applicable) or download the files.**

2.  **Create a virtual environment (recommended):**
    ```bash
    python -m venv venv
    source venv/bin/activate  # On Windows use `venv\Scripts\activate`
    ```

3.  **Install dependencies:**
    Make sure you have `pip` installed.
    ```bash
    pip install -r requirements.txt
    ```

4.  **Run the application:**
    ```bash
    python app.py
    ```
    The application will typically be available at `http://127.0.0.1:5000/`.

## How to Use

1.  Open your web browser and navigate to the application's URL.
2.  Click on "Choose file" to select an image or video from your computer.
3.  In the "New filename" field, enter the desired name for your file, **including the correct file extension** (e.g., `mycat.jpg`, `holiday_video.mp4`).
    - If you provide a name without an extension, or with an unsupported extension, the application will try to use the original file's extension.
4.  Click the "Upload" button.
5.  You will see a message indicating whether the upload was successful or if any errors occurred.
6.  Uploaded files will be saved in the `uploads` folder in the project's root directory.

## Project Structure

-   `app.py`: The main Flask application file containing the backend logic.
-   `templates/index.html`: The HTML page for the uploader.
-   `uploads/`: Directory where uploaded files are stored (created automatically).
-   `requirements.txt`: Python dependencies for the project.
-   `README.md`: This file.

**Note:** For `render_template` to find `index.html` correctly, Flask expects it to be in a folder named `templates`. The `app.py` uses `render_template('index.html')`. This README assumes `index.html` is (or will be) in a `templates` directory.
