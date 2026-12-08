import numpy as np
from typing import NamedTuple

class Term(NamedTuple):
  coeff: int
  var: str

class Equation(NamedTuple):
  lhs: list[Term]
  rhs: int

"""
Parse input
"""
with open("res/day7.txt") as f:
  variables = set()
  equations: list[Equation] = []

  for line in f.read().splitlines():
    loc, instr = line.split(" is ")
    variables.add(loc)

    if instr.startswith("at"): # X is at 123,456 -> (x1, x2) = (123, 456)
      x, y = instr.split()[1].split(",")
      equations.extend([
        Equation([Term(1, loc+"1")], int(x)),
        Equation([Term(1, loc+"2")], int(y)),
      ])
    elif "from" in instr: # Y is -2,+8 from X -> (y1, y2) - (x1, x2) = (-2, 8)
      delta, _, ref = instr.split()
      variables.add(ref)
      x, y = delta.split(",")
      equations.extend([
        Equation([Term(1, loc+"1"), Term(-1, ref+"1")], int(x)),
        Equation([Term(1, loc+"2"), Term(-1, ref+"2")], int(y)),
      ])
    elif instr.startswith("between"): # Z is between X and Y -> 2 * Z - X - Y = 0
      _, lhs, _, rhs = instr.split()
      variables.update([lhs, rhs])
      equations.extend([
        Equation([Term(2, loc+"1"), Term(-1, lhs+"1"), Term(-1, rhs+"1")], 0),
        Equation([Term(2, loc+"2"), Term(-1, lhs+"2"), Term(-1, rhs+"2")], 0),
      ])

"""
Solution
"""
vars_vec = []
for var in variables:
  vars_vec.extend([var+"1", var+"2"])
n = len(vars_vec)

coeffs_matrix = []
res_vec = []
for i, e in enumerate(equations):
  res_vec.append(e.rhs)

  coeffs_row = [0 for _ in range(n)]
  for term in e.lhs:
    coeffs_row[vars_vec.index(term.var)] = term.coeff
  coeffs_matrix.append(coeffs_row)

A = np.asarray(coeffs_matrix)
b = np.asarray(res_vec)
x, _, _, _ = np.linalg.lstsq(A, b)

print(f"{round(x[vars_vec.index("X1")])},{round(x[vars_vec.index("X2")])}")