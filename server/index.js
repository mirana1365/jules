require('dotenv').config();
const express = require('express');
const cors = require('cors');
const bcrypt = require('bcrypt');
const jwt = require('jsonwebtoken');
// In a real app, you would use a proper DB connection module
// For now, we'll keep it simple
// const db = require('./db');

const app = express();
const PORT = process.env.PORT || 5000;

// Middleware
app.use(cors());
app.use(express.json()); // for parsing application/json

// Placeholder for database connection
// async function connectDb() {
//   try {
//     await db.connect();
//     console.log('PostgreSQL connected');
//   } catch (err) {
//     console.error('Connection error', err.stack);
//   }
// }
// connectDb();


// Routes will be defined here
app.use('/api/auth', require('./routes/auth'));

app.get('/', (req, res) => {
  res.send('Consultation Booking API is running...');
});


app.listen(PORT, () => {
  console.log(`Server is running on port ${PORT}`);
});
