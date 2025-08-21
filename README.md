
# Socket Programming Assignment

## Introduction
This project demonstrates a **TCP Client-Server communication system** in C#.
The client and server exchange encrypted messages over the network using **AES encryption**.

---

## Project Structure
- **Client**
  - Program.cs – Client-side logic for sending and receiving messages.
  - EncryptDecrypt.cs – AES encryption/decryption utility.

- **Server**
  - Program.cs – Server-side logic for handling requests.
  - EncryptDecrypt.cs – AES encryption/decryption utility.

---

## Working
1. The **client** takes input in the format:
   ```
   SetX-Value
   ```
   Example: `SetA-Two`

2. The input is **encrypted** and sent to the server.

3. The **server** validates it against the dataset:
   ```
   SetA : { One=1, Two=2 }
   SetB : { Three=3, Four=4 }
   SetC : { Five=5, Six=6 }
   SetD : { Seven=7, Eight=8 }
   SetE : { Nine=9, Ten=10 }
   ```

4. If valid, the server sends the **current system time** `n` times at 1-second intervals (`n` = dataset value).

5. The client **decrypts** and displays the server response.

---

## Example
**Input (Client):**
```
SetA-Two
```

**Output (Client):**
```
Server Response:
2
09-05-2020 15:30:30
09-05-2020 15:30:31
```

---

## How to Run
1. Start the **Server** project:
   ```bash
   dotnet run
   ```
2. Start the **Client** project:
   ```bash
   dotnet run
   ```
3. Enter your request in the client console.

---
