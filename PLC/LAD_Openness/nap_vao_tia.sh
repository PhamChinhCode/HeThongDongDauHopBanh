#!/bin/sh
# Sinh lại XML rồi nhập vào PLC_2 (TIA Portal phải đang mở dự án). Chạy trong Git Bash:
#   sh nap_vao_tia.sh            nhập tất cả rồi biên dịch
#   sh nap_vao_tia.sh 07 08      chỉ nhập các file bắt đầu bằng 07, 08
cd "$(dirname "$0")"
export PYTHONIOENCODING=utf-8
python chuong_trinh.py > /dev/null || exit 1
T=./TiaTool.exe
if [ $# -eq 0 ]; then set -- 01 12 12b 02 03 04 05 06 07 08 09 10 11 13 14; fi
for k in "$@"; do
  for f in xml/${k}_*.xml; do
    out=$($T import PLC_2 "$(cygpath -wa "$f")" 2>&1)
    echo "$out" | grep -v "^   at "
    echo "$out" | grep -q "^LOI" && exit 1
  done
done
$T compile PLC_2
