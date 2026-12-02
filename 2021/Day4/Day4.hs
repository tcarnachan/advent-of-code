main = do
  contents <- readFile "input.txt"
  let tmp = lines contents
  print tmp