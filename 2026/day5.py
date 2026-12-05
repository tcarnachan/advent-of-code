from itertools import product

with open("res/day5.txt") as f:
  buttons = [btn[1:-1] for btn in f.read().split()]

def to_oct(val):
  res, mul = 0, 1
  while val > 0:
    res += (val % 8) * mul
    mul *= 10
    val //= 8
  return res

def replace_digit(val, a, b):
  return int(str(val).replace(a, b))

def apply(curr, btn):
  if btn == "oct": return to_oct(curr)
  if btn == "bksp": return curr // 10
  if btn[0] == "*": return curr * int(btn[1])
  if btn[0] == "/": return curr // int(btn[1])
  if "->" in btn: return replace_digit(curr, *btn.split("->"))
  return curr * 10 + int(btn)

# Part 1
nums = set()
for btns in product(buttons, repeat=3):
  curr = 0
  for b in btns:
    curr = apply(curr, b)
    nums.add(curr)
print(sum(nums))

# Part 2
to_visit, seen = [0], {0}
while to_visit:
  curr = to_visit.pop()
  for b in buttons:
    res = apply(curr, b)
    if res < 10000 and res not in seen:
      to_visit.append(res)
      seen.add(res)
print(sum(seen))