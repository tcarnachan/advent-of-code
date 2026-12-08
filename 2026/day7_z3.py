from z3 import RealVector, Solver, sat

with open("res/day7.txt") as f:
  instrs = f.read().splitlines()

variables = dict()
def get_var(var):
  if var not in variables:
    variables[var] = RealVector(var, 2)
  return variables[var]

solver = Solver()
for line in instrs:
  loc, instr = line.split(" is ")
  X = get_var(loc)

  if instr.startswith("at"): # X is at 123,456
    x, y = map(int, instr.split()[1].split(","))
    solver.add(X[0] == x, X[1] == y)
  elif "from" in instr: # X is -2,+8 from Y
    delta, _, ref = instr.split()
    Y = get_var(ref)
    dx, dy = map(int, delta.split(","))
    solver.add(X[0] == Y[0] + dx, X[1] == Y[1] + dy)
  elif instr.startswith("between"): # X is between Y and Z
    _, lhs, _, rhs = instr.split()
    Y, Z = get_var(lhs), get_var(rhs)
    solver.add(X[0] == (Y[0] + Z[0]) / 2, X[1] == (Y[1] + Z[1]) / 2)

if solver.check() == sat:
    model = solver.model()
    for target in map(get_var, ["SHOVEL", "X"]):
      print(f"{model[target[0]]},{model[target[1]]}")
else:
    print("No solution exists.")