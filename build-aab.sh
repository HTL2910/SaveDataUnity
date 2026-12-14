#!/bin/zsh
# Build AAB ký bằng upload key. Mật khẩu chỉ được hỏi trong terminal, không lưu ra file.
cd "${0:A:h}" || exit 1
export MF_KEYSTORE_PATH="${MF_KEYSTORE_PATH:-$HOME/Keystores/matchfruits-upload.jks}"
export MF_KEY_ALIAS="${MF_KEY_ALIAS:-upload}"
read -rs "MF_KEYSTORE_PASS?Mật khẩu keystore: "; echo
read -rs "MF_KEY_PASS?Mật khẩu key (Enter nếu giống keystore): "; echo
export MF_KEYSTORE_PASS MF_KEY_PASS
LOG="Logs/build-aab.log"; mkdir -p Logs
echo "Đang build, chờ vài phút..."
/Applications/Unity/Hub/Editor/6000.0.58f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -nographics \
  -projectPath "$PWD" -buildTarget Android -executeMethod BuildAAB.Build -logFile "$LOG"
code=$?
unset MF_KEYSTORE_PASS MF_KEY_PASS
grep -E "BUILD OK|BUILD FAILED|password|keystore was tampered|error CS" "$LOG" | head -15
echo "Xong, mã thoát: $code"
