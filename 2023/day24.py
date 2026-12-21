import numpy as np

with open("inputs/day24.txt") as f:
  lines = []
  for l in f.read().splitlines():
    pos, vel = [[int(c) for c in vec.split(", ")] for vec in l.split(" @ ")]
    lines.append((pos, vel))

"""
Part 1
[x1]   [vx1]    [x2] + [vx2]
[y1] + [vy1]t1 = [y2] + [vy2]t2

x1 + vx1*t1 = x2 + vx2*t2
t1 = [(x2 - x1) + vx2*t2] / vx1

y1 + vy1*t1 = y2 + vy2*t2
y1 + vy1*[(x2 - x1) + vx2*t2] / vx1 = y2 + vy2*t2
(y1 - y2)*vx1 + vy1*(x2 - x1) + vy1*vx2*t2 = vx1*vy2*t2
t2 = [(y1 - y2)*vx1 + vy1*(x2 - x1)] / (vx1*vy2 - vy1*vx2)
"""
TEST_MIN, TEST_MAX = 200000000000000, 400000000000000
res = 0
for i, (p1, v1) in enumerate(lines):
  x1, y1, _ = p1
  vx1, vy1, _ = v1
  for p2, v2 in lines[i + 1:]:
    x2, y2, _ = p2
    vx2, vy2, _ = v2
    
    denom = vx1 * vy2 - vy1 * vx2
    if denom == 0: continue # Parallel
    t2 = ((y1 - y2) * vx1 + vy1 * (x2 - x1)) / denom
    t1 = ((x2 - x1) + vx2 * t2) / vx1

    if (TEST_MIN <= x1 + vx1 * t1 <= TEST_MAX and
        TEST_MIN <= y1 + vy1 * t1 <= TEST_MAX and
        t1 >= 0 and t2 >= 0):
      res += 1
print(res)

"""
Part 2
(1): p1 + v1*t1 = p + v*t1
     ...
(n): pn + vn*tn = p + v*tn

Rearranging (i) gives pi - p = (v - vi) * ti,
so (pi - p) x (v - vi) = 0

(pi - p) x v - (pi - p) x vi = 0
vi x (pi - p) - v x (pi - p) = 0
(vi x pi) - (vi x p) - (v x pi) + (v x p) = 0
-(v x p) = (vi x pi) - (vi x p) - (v x pi)

-(v x p) is a constant, so subbing in i = 1, 2 then equating:
(v1 x p1) - (v1 x p) - (v x p1) = (v2 x p2) - (v2 x p) - (v x p2)
(v1 x p1) + (p x v1) - (v x p1) = (v2 x p2) + (p x v2) - (v x p2)
(v1 x p1) - (v2 x p2) = p x (v2 - v1) + v x (p1 - p2)

Define a = v2 - v1, b = p1 - p2:
(v1 x p1) - (v2 x p2) = (p[0] p[1] p[2]) x (a0 a1 a2) + (v[0] v[1] v[2]) x (b0 b1 b2)
  [ p[1]a2 - p[2]a1 + v[1]b2 - v[2]b1 ]
  [ p[2]a0 - p[0]a2 + v[2]b0 - v[0]b2 ]
= [ p[0]a1 - p[1]a0 + v[0]b1 - v[1]b0 ]

Define X = (*p, *v)
"""

A, B = [], []
for i, j in [(0, 1), (2, 3)]:
  p1, v1, p2, v2 = [np.array(vec) for vec in lines[i] + lines[j] ]
  B.extend((np.cross(v1, p1) - np.cross(v2, p2)).tolist())

  a = v2 - v1
  b = p1 - p2
  A.extend([
    [0, a[2], -a[1], 0, b[2], -b[1]],
    [-a[2], 0, a[0], -b[2], 0, b[0]],
    [a[1], -a[0], 0, b[1], -b[0], 0]
  ])
X = np.linalg.solve(A, B)
p, v = X[:3], X[3:]
# Not exact due to computer representation, guessed the rounding
print(round(sum(p)))