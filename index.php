<?php
$message = "";
if ($_SERVER["REQUEST_METHOD"] == "POST" && isset($_FILES['uploaded_file'])) {
    $uploaded_file = $_FILES['uploaded_file'];
    $new_file_name = $_POST['new_file_name'];

    // Validation
    if (empty($new_file_name)) {
        $message = "New file name cannot be empty.";
    } elseif ($uploaded_file['error'] !== UPLOAD_ERR_OK) {
        $message = "Error uploading file: " . $uploaded_file['error'];
    } else {
        // Directory Creation
        $upload_dir = 'uploads/';
        if (!is_dir($upload_dir)) {
            if (!mkdir($upload_dir, 0777, true)) {
                $message = "Failed to create upload directory.";
            }
        }

        // File Processing (if validation passes and directory exists/is created)
        if (empty($message)) { // Proceed only if no prior errors
            // 1. Get the original file's extension
            $original_extension = strtolower(pathinfo($uploaded_file['name'], PATHINFO_EXTENSION));

            // 2. Prepare the base name from new_file_name
            $base_name_from_input = $new_file_name; // Use $new_file_name from POST

            // 3. Remove any existing extension from $base_name_from_input
            $dot_pos = strrpos($base_name_from_input, '.');
            if ($dot_pos !== false) {
                $base_name_from_input = substr($base_name_from_input, 0, $dot_pos);
            }

            // 4. Sanitize this $base_name_from_input
            $sanitized_base_name = preg_replace("/[^a-zA-Z0-9._-]+/", "_", trim($base_name_from_input));

            // Ensure $sanitized_base_name is not empty after sanitization
            if (empty($sanitized_base_name)) {
                $message = "Invalid new file name. Please provide a valid name.";
            } else {
                // 5. Construct the target file path
                // Ensure $original_extension is not empty. If it is, it means the original file had no extension.
                if (!empty($original_extension)) {
                    $target_file = $upload_dir . $sanitized_base_name . '.' . $original_extension;
                } else {
                    // Handle case where original file has no extension
                    $target_file = $upload_dir . $sanitized_base_name;
                }

                if (move_uploaded_file($uploaded_file['tmp_name'], $target_file)) {
                    $message = "File uploaded successfully as " . basename($target_file);
                } else {
                    $message = "Sorry, there was an error uploading your file.";
                }
            }
        }
    }
}
?>
<!DOCTYPE html>
<html>
<head>
    <title>File Upload</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
    <button id="theme-switcher">Toggle Theme</button>
    <div class="container">
        <h1>File Uploader</h1>
        <?php 
        if (!empty($message)) {
            $status_class = 'success'; // Default to success
            if (strpos($message, "Error") !== false || 
                strpos($message, "Failed") !== false || 
                strpos($message, "Sorry") !== false ||
                strpos($message, "cannot be empty") !== false) {
                $status_class = 'error';
            }
            echo "<p class='message $status_class'>$message</p>";
        }
        ?>
        <form method="POST" enctype="multipart/form-data">
            <label for="uploaded_file">Choose a file:</label>
            <input type="file" name="uploaded_file" id="uploaded_file"><br><br>
            
            <label for="new_file_name">Desired file name:</label>
            <input type="text" name="new_file_name" id="new_file_name"><br><br>
            
            <input type="submit" value="Upload">
        </form>
    </div>
    
    <script>
    const themeSwitcher = document.getElementById('theme-switcher');
    const body = document.body;

    // Function to apply theme
    function applyTheme(theme) {
        if (theme === 'dark') {
            body.classList.add('dark-theme');
            themeSwitcher.textContent = 'Switch to Light Mode';
        } else {
            body.classList.remove('dark-theme');
            themeSwitcher.textContent = 'Switch to Dark Mode';
        }
    }

    // Load saved theme from localStorage
    const currentTheme = localStorage.getItem('theme');
    if (currentTheme) {
        applyTheme(currentTheme);
    } else {
        // Default to light theme if no preference saved
        applyTheme('light');
    }

    themeSwitcher.addEventListener('click', () => {
        let newTheme = 'light';
        if (body.classList.contains('dark-theme')) {
            localStorage.setItem('theme', 'light');
        } else {
            newTheme = 'dark';
            localStorage.setItem('theme', 'dark');
        }
        applyTheme(newTheme);
    });
    </script>
</body>
</html>
