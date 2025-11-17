const express = require('express');
const router = express.Router();
const bcrypt = require('bcrypt');
const jwt = require('jsonwebtoken');

// This is a placeholder for your database.
// In a real application, you would query your database.
const users = []; // In-memory user store for demonstration

// @route   POST /api/auth/register
// @desc    Register a new user
// @access  Public
router.post('/register', async (req, res) => {
    try {
        const { full_name, email, password } = req.body;

        // Basic validation
        if (!full_name || !email || !password) {
            return res.status(400).json({ msg: 'Please enter all fields' });
        }

        // Check for existing user (placeholder)
        const existingUser = users.find(user => user.email === email);
        if (existingUser) {
            return res.status(400).json({ msg: 'User already exists' });
        }

        // Hash the password
        const salt = await bcrypt.genSalt(10);
        const password_hash = await bcrypt.hash(password, salt);

        // Save the user (placeholder)
        const newUser = { id: users.length + 1, full_name, email, password_hash };
        users.push(newUser);

        // Create and sign a JWT
        const payload = { user: { id: newUser.id } };
        jwt.sign(
            payload,
            process.env.JWT_SECRET || 'your_default_secret', // Use an environment variable for the secret
            { expiresIn: '5h' },
            (err, token) => {
                if (err) throw err;
                res.status(201).json({ token });
            }
        );
    } catch (err) {
        console.error(err.message);
        res.status(500).send('Server Error');
    }
});

// @route   POST /api/auth/login
// @desc    Authenticate user and get token
// @access  Public
router.post('/login', async (req, res) => {
    try {
        const { email, password } = req.body;

        // Basic validation
        if (!email || !password) {
            return res.status(400).json({ msg: 'Please enter all fields' });
        }

        // Find user (placeholder)
        const user = users.find(user => user.email === email);
        if (!user) {
            return res.status(400).json({ msg: 'Invalid credentials' });
        }

        // Check password
        const isMatch = await bcrypt.compare(password, user.password_hash);
        if (!isMatch) {
            return res.status(400).json({ msg: 'Invalid credentials' });
        }

        // Create and sign a JWT
        const payload = { user: { id: user.id } };
         jwt.sign(
            payload,
            process.env.JWT_SECRET || 'your_default_secret',
            { expiresIn: '5h' },
            (err, token) => {
                if (err) throw err;
                res.json({ token });
            }
        );
    } catch (err) {
        console.error(err.message);
        res.status(500).send('Server Error');
    }
});


module.exports = router;
