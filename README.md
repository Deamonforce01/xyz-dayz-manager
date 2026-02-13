# XYZ Dayz Manager

## Backend

### Directory Structure
- `backend/`
  - `src/` - Contains the source code for the backend.
  - `tests/` - Contains unit and integration tests.
  - `Dockerfile` - Dockerfile for containerization.
  
### Sample Backend File
```javascript
// backend/src/index.js
const express = require('express');
const app = express();

app.get('/', (req, res) => {
    res.send('Hello, XYZ Dayz Manager!');
});

const PORT = process.env.PORT || 3000;
app.listen(PORT, () => {
    console.log(`Server is running on port ${PORT}`);
});
```