# 🎓 Smart School Timetable System

A **production-ready backend system** that automatically generates optimized school timetables using advanced algorithmic techniques.

---

## 🚀 Overview

This project solves the **school timetable scheduling problem**, one of the most complex real-world constraint problems.

The system generates a weekly timetable for a school with:

- 📅 5 days per week (Monday → Friday)
- ⏰ 6 periods per day
- 👨‍🏫 Multiple teachers
- 🏫 Multiple classes
- 📘 Multiple subjects

---

## 🎯 Objectives

The system ensures:

- ✅ No teacher conflicts
- ✅ No class conflicts
- ✅ Maximum 2 same subjects per day per class
- ✅ Teacher break time included
- ✅ Teacher workload balance
- ✅ Teacher subject & grade qualification respected
- ✅ Subject priority handled (High / Medium / Low)

---

## 🧠 Problem Type

This problem is modeled as a:

> **Constraint Satisfaction Problem (CSP)**

Where:

- **Variables** → Time slots (Class + Day + Period)
- **Domains** → Possible (Subject + Teacher)
- **Constraints** → Rules that must not be violated

---

## ⚙️ Algorithm Strategy

After evaluating multiple approaches, the final solution is:

```txt
Hybrid Algorithm = Greedy + CSP + Limited Backtracking + Scoring
https://chatgpt.com/share/69f603c0-96b8-83eb-b2ba-403ab09866ae
https://chatgpt.com/share/69f603e2-a188-83eb-a1a4-bb6b87046f2d
# 🧠 Timetable Generation Algorithms

This project uses a combination of algorithms to generate an optimized school timetable while satisfying multiple constraints such as teacher availability, subject limits, and scheduling conflicts.

---

## ⚡ 1. Greedy Algorithm

### 🔹 How it works

The Greedy algorithm builds the timetable step by step by always choosing the **best immediate option**.

### 🔹 Steps

1. Sort subjects by priority (High → Low)
2. For each lesson:

   * Find the first available teacher
   * Find the first free time slot
   * Assign the lesson

### 🔹 Advantages

* Fast
* Simple to implement
* Works well for small datasets

### 🔹 Disadvantages

* Can lead to poor global solutions
* Early decisions may cause conflicts later

### 🔹 Time Complexity

O(n × s)

---

## 🔁 2. Backtracking Algorithm

### 🔹 How it works

Backtracking tries all possible combinations until it finds a valid timetable.

### 🔹 Steps

1. Select a lesson
2. Try placing it in a valid slot
3. If conflict occurs:

   * Undo the assignment
   * Try another slot
4. Repeat until all lessons are scheduled

### 🔹 Advantages

* Guarantees a correct solution (if one exists)

### 🔹 Disadvantages

* Very slow for large datasets
* Exponential complexity

### 🔹 Time Complexity

O(sⁿ)

---

## 🧩 3. Hybrid Algorithm (Recommended)

This system uses a hybrid approach combining:

* Greedy
* Backtracking
* MRV (Minimum Remaining Values)
* Forward Checking

---

### 🔹 Step 1: Generate Lessons

Create all required lessons based on:

* Subjects
* Teachers
* Classes

---

### 🔹 Step 2: Apply MRV

MRV selects the lesson with the **fewest available options first**.

✅ Example:

* Math → 1 teacher → Hard → Choose first
* Art → 5 teachers → Easy → Choose later

---

### 🔹 Step 3: Apply Forward Checking

Before assigning a lesson, check if the decision will block future assignments.

❌ If it causes future conflicts → reject
✅ If safe → continue

---

### 🔹 Step 4: Assign Lesson

Place the lesson in the best available slot.

---

### 🔹 Step 5: Backtracking (if needed)

If no valid solution is found:

* Remove last assignment
* Try another option

---

## 🔄 Full Algorithm Flow

Start → Generate Lessons → Apply MRV → Forward Check → Assign → Repeat → Backtrack if needed → Done

---

# 🧱 Constraint Extensions

---

## ⏱️ 1. Teacher Break Constraint

Each teacher must have at least **1 free period per day**.

### ✔️ Valid

Teacher has at least one empty period.

### ❌ Invalid

Teacher is assigned all 6 periods.

---

## 🚫 2. No Teacher Conflict

A teacher cannot teach two classes at the same time.

### ✔️ Valid

Teacher assigned to only one class per period.

### ❌ Invalid

Same teacher assigned to multiple classes at the same time.

---

## 📚 3. Subject Limit Per Day

Each class can have a maximum of **2 sessions of the same subject per day**.

---

## 🎯 Why Hybrid is Best

The Hybrid algorithm provides:

* High solution quality
* Reduced conflicts
* Balanced performance

It avoids the weaknesses of Greedy and reduces the heavy cost of Backtracking.

---

## 🚀 Recommendation

Use the **Hybrid Algorithm** for:

* Medium to large datasets
* Real-world school systems
* API-based timetable generation

---
