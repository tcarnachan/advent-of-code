with open("res/day8.txt") as f:
  seed, start, length = [l.split(": ")[1] for l in f.read().splitlines()]
  start, length = int(start), int(length)

password = seed
n = 0
while len(password) < start + length:
  password = password + password[n:n+n+1][::-1]
  n += 1
print(password[start-1:start+length-1])

start += 100000000000000
curr, n = len(seed), 1
boundaries = [curr]
while curr < start + length:
  curr += n
  boundaries.append(curr)
  n += 1

def get_char_at(i):
  if i < boundaries[0]: return seed[i]
  for b_ix in range(len(boundaries) - 1, -1, -1):
    if i >= boundaries[b_ix]:
      # This boundary contains characters taken from b_ix, b_ix+1, ...b_ix+b_ix
      # but in reverse, so the character N chacters after the boundary comes
      # from the character at b_ix + b_ix - N
      taken_from = 2 * b_ix - (i - boundaries[b_ix])
      return get_char_at(taken_from)
  
password = ""
for i in range(start, start + length):
  password += get_char_at(i - 1)
print(password)