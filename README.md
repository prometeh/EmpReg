# EmpReg AKA employee registraion
it's a simple cli app that you can use to add employee with their salary and list the staff.
the data is persistence by making a db.txt next to the binary as database, with bare bone serialization/deserialization functionality.

## commands
* EmpReg *-h* or *--help*        -----------------------------                shows the small howto
* EmpReg list                ------------------------------                lists the staff
* EmpReg add <*name*> <*salary*> ------------------------------          for adding members to the staff where **name** is the name of employee and **salary** is the salary (only numerical) of them
