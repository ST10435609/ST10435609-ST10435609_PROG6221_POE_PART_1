# Cybersecurity Awareness Chatbot

This project is a C# console-based chatbot for creating awareness on basic cybersecurity topics.

The chatbot engages with users, responds to basic questions, and offers recommendations for safe practices while browsing online.



-Features
 Displays an ASCII logo at startup
 Plays a greeting sound using SoundPlayer
 Asks for the user's name and personalizes responses
 Responds to basic cybersecurity questions:
1 Password safety
2 Phishing
3 Safe browsing
 Handles invalid or empty input
 Uses colored text and structured formatting for better UI
 Includes a typing effect for a more natural conversation

-Technologies Used
 C# (.NET)
 Console Application
 GitHub Actions (CI)

-How to Run the Application
1. Open the project in Visual Studio
2. Ensure the following files are included:
  - `logo.jpg`
  - `greeting.wav`
3. Set both files to:
  - **Copy to Output Directory → Copy if newer**
4. Run the program


-How to Use the Chatbot
1. Enter your name when prompted
2. Ask questions such as:
  - "How are you?"
  - "What is phishing?"
  - "Tell me about password safety"
3. Type `exit` to close the chatbot


Program Flow
1. The program starts in `Main()`
2. Displays ASCII logo
3. Plays greeting sound
4. Starts chatbot logic
5. User interacts with chatbot until typing `exit`



-Input Validation
 The chatbot checks for empty input
 Prompts the user to try again if input is invalid
 Provides a default response if the question is not understood

-GitHub & CI Setup
This project uses **GitHub Actions** for Continuous Integration.

-The CI workflow:

 Dependency restoration
 Project building

Formatting checks

-YouTube video link:
https://youtu.be/CcmNFci4VQw
<img width="1352" height="643" alt="yt" src="https://github.com/user-attachments/assets/5fa63b06-fddd-4174-b3e6-c64ad8aeaad0" />


workflow file:


<img width="1914" height="956" alt="workflow-1" src="https://github.com/user-attachments/assets/4403a2ef-a3c8-486e-84af-1fcfdfc32ee0" />

<img width="1899" height="899" alt="workflow-3" src="https://github.com/user-attachments/assets/3568db1e-80e7-4475-b7e0-c9d8251503e2" />
