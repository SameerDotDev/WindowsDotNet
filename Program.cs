// ============================================================
// FILE: Program.cs
// PU
//RPOSE: Entry point of the application. Contains all the
//          user-interaction logic: reading input, controlling
//          the menu loop, and displaying reports.
// *** BUG FIXED ***
// In the original file, TryReadName() and TryReadInt() were
// declared INSIDE the Main() method body, which is illegal in C#.
// Methods can only be declared at the CLASS level, not inside
// another method. They have been moved to the correct location.
// ============================================================

// --- USING DIRECTIVES ---
// Import namespaces so we can use their classes without the full path.
using System;                       // Console, ConsoleKeyInfo, ConsoleKey
using System.Collections.Generic;  // List<T>
using System.Linq;                  // LINQ extension methods
namespace StudentsDetailsProgram;


// --- NAMESPACE ---
// 'StudentsDetailsProgram' is the shared namespace for all three files.
// Because all files use the same namespace, the class Program can
// directly use Student and DatabaseHelper without any extra import.
//
// What is a namespace?
//   A namespace is like a folder/package name that groups related
//   classes together and prevents naming conflicts.
//
// Syntax:  namespace <Name> { ... }


// --- CLASS: Program ---
// Every C# console application must have a class containing Main().
// 'class' keyword creates a blueprint. 'Program' is its name.
// The class is implicitly 'internal' (only visible within this project).
class Program
{
    // --------------------------------------------------------
    // STATIC FIELD: db
    // A static field belongs to the CLASS itself, not to any one
    // object instance. This means we share ONE DatabaseHelper
    // across all methods in Program without passing it around.
    //
    // Syntax:  static <Type> <fieldName> = <initialValue>;
    // 'new DatabaseHelper()' creates one DatabaseHelper object
    // and stores it here for the entire lifetime of the program.
    // --------------------------------------------------------
    static DatabaseHelper db = new DatabaseHelper();


    // ============================================================
    // METHOD: Main  — THE ENTRY POINT
    // When you run a C# program, the runtime looks for and calls
    // exactly this method signature to start execution.
    //
    // Syntax:  static void Main(string[] args)
    //   static  → belongs to the class, not an instance
    //   void    → returns nothing (no return value)
    //   string[] args → command-line arguments (not used here)
    // ============================================================
    static void Main(string[] args)
    {
        // Print a header to the console.
        // Console.WriteLine() prints a line of text then moves to
        // the next line (like pressing Enter).
        Console.WriteLine("=== Student Data Entry System ===");

        // --- BOOLEAN FLAG ---
        // 'bool' stores true or false.
        // We use this flag to control the outer while loop.
        // As long as enteringData is true, we keep asking for grades.
        bool enteringData = true;

        // --- WHILE LOOP ---
        // Repeats the block of code inside { } as long as the
        // condition in ( ) is true.
        // Syntax:  while (<condition>) { ... }
        while (enteringData)
        {
            // Prompt the user to type a grade number.
            // Console.Write() prints text WITHOUT moving to next line,
            // so the user's cursor appears right after the colon.
            Console.Write("\nEnter Grade (1 to 10): ");

            // --- int.TryParse ---
            // Reads a line of text from the console and tries to
            // convert it to an integer.
            // Syntax:  int.TryParse(<string>, out int <variable>)
            //   Returns: true  → conversion succeeded, value is in 'grade'
            //            false → the text was not a valid number
            // 'out' means the method will WRITE a value into 'grade'
            // for us (output parameter).
            //
            // The full condition also checks the range (1–10).
            // '||' means OR — if either side is true, the whole thing is true.
            // '<' means less than, '>' means greater than.
            if (!int.TryParse(Console.ReadLine(), out int grade) || grade < 1 || grade > 10)
            {
                // Tell the user what went wrong and loop back to ask again.
                Console.WriteLine("Invalid grade. Please enter a number between 1 and 10.");

                // 'continue' skips the rest of this loop iteration and
                // goes straight back to the 'while' condition check.
                continue;
            }

            // --- STRING INTERPOLATION ---
            // $"..." lets you embed variable values inside a string using {}.
            // Syntax:  $"text {variable} more text"
            Console.WriteLine($"\nEntering details for Grade {grade} (Max 10 students).");
            Console.WriteLine("Press F1 at any input point to shift to a new grade/finish.\n");

            // --- FOR LOOP ---
            // Runs a block of code a set number of times.
            // Syntax:  for (<init>; <condition>; <increment>) { ... }
            //   int i = 1    → start counter at 1
            //   i <= 10      → keep going while i is 10 or less
            //   i++          → add 1 to i after each iteration
            // This loop enters up to 10 students per grade.
            for (int i = 1; i <= 10; i++)
            {
                // Print which student number we are entering (e.g. "--- Student #3 ---")
                Console.WriteLine($"--- Student #{i} ---");

                // --- CALL TryReadName ---
                // TryReadName is a helper method defined below in this class.
                // 'out string name'    → the method will write the entered name here
                // 'out bool f1Pressed' → the method will write true here if F1 was pressed
                // Returns: true  → name was entered successfully
                //          false → F1 was pressed or an error occurred
                if (!TryReadName(out string name, out bool f1Pressed))
                {
                    // If F1 was pressed, break out of the for loop
                    // and go back to asking for a new grade.
                    // 'break' exits the nearest enclosing loop immediately.
                    if (f1Pressed) break;
                    break; // also break for empty/invalid name
                }

                // Ask for total marks possible for the exam.
                // 'out f1Pressed' reuses the same variable (no need to re-declare
                // because 'out' here refers to the same bool variable above —
                // it was declared with 'out bool' on first use above).

                // because 'out' here refers to the same bool variable above —
                // it was declared with 'out bool' on first use above).
                if (!TryReadInt("Enter Englsih Marks Possible: ", out int englishMarks, out f1Pressed))
                {
                    if (f1Pressed) break;
                    break;
                }

                // Ask for the marks this student actually obtained.
                if (!TryReadInt("Enter Science Marks Obtained: ", out int scienceMarks, out f1Pressed))
                {
                    if (f1Pressed) break;
                    break;
                }
                if (!TryReadInt("Enter math Marks Obtained: ", out int mathMarks, out f1Pressed))
                {
                    if (f1Pressed) break;
                    break;
                }
                if (!TryReadInt("Enter Lang Marks Obtained: ", out int languageMarks, out f1Pressed))
                {
                    if (f1Pressed) break;
                    break;
                }
                if (!TryReadInt("Enter Social Science Marks Obtained: ", out int socialScienceMarks, out f1Pressed))
                {
                    if (f1Pressed) break;
                    break;
                }


                // --- CREATE A STUDENT OBJECT ---
                // 'new Student(...)' calls the Student constructor
                // and creates an object in memory with the entered data.
                // Syntax:  <ClassName> <variable> = new <ClassName>(<args>);
                Student student = new Student(name, grade, englishMarks,mathMarks,scienceMarks,languageMarks,socialScienceMarks);

                // --- SAVE TO DATABASE ---
                // db.SaveStudent() returns true on success, false on failure.
                // We store the result in 'saved' to show the correct message.
                bool saved = db.SaveStudent(student);

                // --- IF-ELSE STATEMENT ---
                // Executes one block or the other depending on the condition.
                // Syntax:  if (<condition>) { ... } else { ... }
                if (saved)
                {
                    Console.WriteLine("Student details saved successfully to SQL database.\n");
                }
                else
                {
                    Console.WriteLine("Failed to save student. See error output for details.\n");
                }

                // Warn the user when the 10-student limit is reached.
                if (i == 10)
                {
                    Console.WriteLine("Maximum limit of 10 students reached for this grade.");
                }
            } // end for loop (students in grade)

            // After filling (or breaking out of) the student loop,
            // ask if the user wants to add another grade or finish.
            Console.WriteLine("\n[Enter] to add another grade | [F1] to finish entry & view reports");

            // Console.ReadKey(true) reads a SINGLE key press.
            // 'true' means the key is NOT echoed (shown) on screen.
            // Returns a ConsoleKeyInfo object with .Key property.
            ConsoleKeyInfo decisionKey = Console.ReadKey(true);

            // If the user pressed F1, stop the outer while loop.
            if (decisionKey.Key == ConsoleKey.F1)
            {
                // Setting the flag to false makes the while condition
                // fail on the next check, ending the loop.
                enteringData = false;
            }

        } // end while (enteringData)

        // After data entry is complete, display the grade reports.
        ShowGradeReports();

    } // end Main


    // ============================================================
    // METHOD: ReadInputOrKey
    // PURPOSE: Reads typed input character-by-character, allowing
    //          the user to press F1 at any time to cancel input.
    //          Handles Backspace for corrections.
    //
    // PARAMETER (out):
    //   f1Pressed → set to true if the user pressed F1
    // RETURNS: the typed string, or string.Empty if F1 was pressed
    //
    // Why character-by-character?
    //   Console.ReadLine() cannot detect F1 mid-input.
    //   By reading each key individually with Console.ReadKey(),
    //   we can intercept F1 before the user presses Enter.
    //
    // 'private' → only methods inside this class can call it.
    // 'static'  → belongs to the class, not an instance object.
    // ============================================================
    static string ReadInputOrKey(out bool f1Pressed)
    {
        // Initialise output parameter to false (F1 not yet pressed)
        f1Pressed = false;

        // 'input' accumulates the characters the user types
        string input = "";

        // Infinite loop — we break out when Enter or F1 is pressed
        // Syntax:  while (true) { ... } — runs forever until 'break'/'return'
        while (true)
        {
            // Read one key press without showing it on screen (intercept=true)
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            // --- CHECK FOR F1 ---
            // ConsoleKey.F1 is an enum value representing the F1 key.
            if (keyInfo.Key == ConsoleKey.F1)
            {
                f1Pressed = true;
                Console.WriteLine(" [F1 Pressed - Exiting current loop]");

                // string.Empty is the same as "" — an empty string with no characters
                return string.Empty;
            }

            // --- CHECK FOR ENTER ---
            // When Enter is pressed, finish reading and return what was typed.
            if (keyInfo.Key == ConsoleKey.Enter)
            {
                Console.WriteLine(); // Move cursor to next line (simulate Enter visually)
                return input;        // Return the accumulated input string
            }

            // --- CHECK FOR BACKSPACE ---
            // If Backspace is pressed AND there is at least one character to delete:
            if (keyInfo.Key == ConsoleKey.Backspace && input.Length > 0)
            {
                // input[..^1] is a C# range expression.
                // Syntax:  array[startIndex..endIndex]
                // '^1' means "one from the end".
                // So [..^1] means "from start up to (but not including) the last character"
                // → effectively removes the last character.
                input = input[..^1];

                // Move cursor back one space, print a space (erasing the char),
                // then move back again so cursor is in the right position.
                // '\b' is the backspace escape character.
                Console.Write("\b \b");
            }
            // --- REGULAR PRINTABLE CHARACTER ---
            // char.IsControl() returns true for special keys (e.g. Tab, Escape).
            // We only want to accept normal printable characters, so we use '!'.
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                // Append the character to our input string.
                // '+=' on a string concatenates (joins) strings.
                input += keyInfo.KeyChar;

                // Show the character on screen so the user can see what they typed.
                Console.Write(keyInfo.KeyChar);
            }

        } // end while (true)
    } // end ReadInputOrKey


    // ============================================================
    // METHOD: TryReadName
    // PURPOSE: Prompts the user to type a student name.
    //          Keeps asking until a non-empty name is entered
    //          or the user presses F1 to cancel.
    //
    // PARAMETERS (out — the method writes values into these):
    //   name       → the name the user typed
    //   f1Pressed  → true if user pressed F1 to cancel
    // RETURNS: true  → name successfully entered
    //          false → user pressed F1 (check f1Pressed)
    //
    // 'out' parameters: unlike normal parameters (which you pass IN),
    // 'out' parameters are WRITTEN by the method and READ by the caller.
    // Syntax:  MethodName(out <Type> <varName>)
    // ============================================================
    static bool TryReadName(out string name, out bool f1Pressed)
    {
        // Initialise both output parameters to safe defaults.
        // Use an empty string instead of null to satisfy non-nullable reference types.
        name = string.Empty;
        f1Pressed = false;

        // Keep looping until we get a valid name or F1 is pressed.
        while (true)
        {
            Console.Write("Enter Name: ");

            // ReadInputOrKey handles character-by-character input
            // and sets f1Pressed if F1 is detected.
            string input = ReadInputOrKey(out f1Pressed);

            // If F1 was pressed, stop and report failure to caller.
            if (f1Pressed) return false;

            // string.IsNullOrWhiteSpace() returns true if the string is:
            //   null, "", or only whitespace (spaces/tabs).
            // '!' inverts the result — we want to check it is NOT empty.
            if (!string.IsNullOrWhiteSpace(input))
            {
                // .Trim() removes leading and trailing whitespace from the string.
                name = input.Trim();
                return true; // success — name is valid
            }

            // If we reach here the name was blank — warn and loop again.
            Console.WriteLine("Name cannot be empty. Press F1 to stop or enter a valid name.");
        }
    } // end TryReadName


    // ============================================================
    // METHOD: TryReadInt
    // PURPOSE: Shows a prompt, then reads a valid integer from the user.
    //          Keeps asking until a valid number is entered or F1 pressed.
    //
    // PARAMETERS:
    //   prompt     → the text to display (e.g. "Enter Total Marks: ")
    //   value  (out) → the integer the user typed (written by this method)
    //   f1Pressed (out) → true if F1 was pressed
    // RETURNS: true  → valid integer entered
    //          false → user pressed F1
    // ============================================================
    static bool TryReadInt(string prompt, out int value, out bool f1Pressed)
    {
        // Initialise output parameters to safe defaults.
        value = 0;       // default int value
        f1Pressed = false;

        while (true)
        {
            // Show the caller-supplied prompt (e.g. "Enter Marks Obtained: ")
            Console.Write(prompt);

            string input = ReadInputOrKey(out f1Pressed);

            // If F1 pressed, stop immediately.
            if (f1Pressed) return false;

            // int.TryParse tries to convert the text to an integer.
            // Returns true on success and stores the number in 'value'.
            if (int.TryParse(input, out value)) return true;

            // The text was not a valid number — ask again.
            Console.WriteLine("Invalid number. Press F1 to stop or enter a valid integer.");
        }
    } // end TryReadInt


    // ============================================================
    // METHOD: ShowGradeReports
    // PURPOSE: After data entry, lets the user select a grade and
    //          view all student records for that grade from the DB.
    //
    // 'void' means this method does not return any value.
    // ============================================================
    static void ShowGradeReports()
    {
        // Console.Clear() wipes all text from the console window
        // for a clean report view.
        Console.Clear();
        Console.WriteLine("=== View SQL Database Records ===");

        // Ask the database for a list of grades that have data.
        // This returns a List<int>, e.g. [1, 3, 7].
        List<int> availableGrades = db.GetAvailableGrades();

        // .Count is a property of List<T> that gives the number of items.
        if (availableGrades.Count == 0)
        {
            Console.WriteLine("No student data available in the database.");
            return; // 'return' in a void method exits the method early.
        }

        // string.Join(separator, collection) converts a list to a single string.
        // e.g. string.Join(", ", [1,3,7]) → "1, 3, 7"
        Console.WriteLine("Available grades with data: " + string.Join(", ", availableGrades));
        Console.Write("Select a grade to view details: ");

        // Read the user's grade choice and try to parse it as an int.
        if (int.TryParse(Console.ReadLine(), out int selectedGrade))
        {
            // List.Contains() checks if the chosen grade is in our list.
            if (availableGrades.Contains(selectedGrade))
            {
                // Fetch all students for this grade from the database.
                List<Student> students = db.GetStudentsByGrade(selectedGrade);
                Console.WriteLine($"\n--- Displaying Data from SQL View for Grade {selectedGrade} ---");

                if (students.Count == 0)
                {
                    Console.WriteLine("No student records found for this grade.");
                }
                else
                {
                    // Print Table Headers
                    // The negative numbers like -15 pad the text with spaces on the right to align columns perfectly.
                    Console.WriteLine($"\n{"Name",-15} | {"Grade",-5} | {"Eng",-5} | {"Sci",-5} | {"Math",-5} | {"SocSci",-6} | {"Lang",-5} | {"Percentage",-10}");
                    Console.WriteLine(new string('-', 78)); // Prints a divider line spanning across the columns

                    // --- FOREACH LOOP ---
                    // Iterates over every item in a collection one by one.
                    foreach (var s in students)
                    {
                        // Print Table Rows matching the width alignments specified in the header
                        Console.WriteLine($"{s.Name,-15} | {s.Grade,-5} | {s.EnglishMarks,-5} | {s.ScienceMarks,-5} | {s.MathMarks,-5} | {s.SocialMarks,-6} | {s.LanguageMarks,-5} | {s.Percentage,8:F2}%");
                    }
                }
            }
            else
            {
                // The typed number is a valid int but not in our available grades list.
                Console.WriteLine("No data available for that specific grade selection.");
            }
        }
        else
        {
            // The user typed something that is not a number at all.
            Console.WriteLine("Invalid entry.");
        }

        // Pause so the user can read the output before the program closes.
        Console.WriteLine("\nPress any key to exit.");
        Console.ReadKey(); // waits for any key press (does not store the key)

    } // end ShowGradeReports

} // end class Program
 // end namespace StudentsDetailsProgram