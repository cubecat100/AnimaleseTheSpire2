# AnimaleseTheSpire2

# English

This is a DLL mod for `Slay the Spire 2` that replaces selected dialogue voices with Animalese-style audio.

## Features

- Plays Animalese-style voice clips during in-game dialogue.
  - Ancient dialogue
  - Architect dialogue and player responses
  - Merchant response when a Foul Potion is thrown
  - Multiplayer end-turn ping dialogue

- Converts Korean Hangul syllables in dialogue text into initial consonants, then plays the matching `padata` voice clips in sequence.
- Uses the `animalese-generator-master` WAV mapping for non-Korean text, including `th`, `sh`, punctuation, repeated-letter skipping, and question intonation.
- Keeps the original game sound effect when replacement voice clips fail to load.
- Skips unsupported characters and handles spaces with dedicated space voice clips.

## Credits

- PyAnimalese: https://github.com/hwi-middle/PyAnimalese
- Original author: Ju Hwijung
- License: MIT License

- animalese-generator-master: bundled local source containing Animalese-style WAV generation logic and sounds
- Original author: equalo-official
- License: MIT License

# Korean

`Slay the Spire 2`의 일부 대화 음성을 Animalese 스타일 음성으로 교체하는 DLL 모드입니다.

## 기능

- 게임에서 진행되는 대화에서 Animalese 스타일 음성을 재생합니다.
  - 고대의 존재 대화, 
  - 아키텍트 대화 및 플레이어 응답
  - 상인 응답 (역겨운 포션 투척)
  - 멀티플레이 종료 턴 핑 

- 대사 텍스트의 한글 완성형 문자를 초성으로 변환해 `padata` 음성 조각을 순차 재생합니다.
- 한글이 아닌 텍스트는 `animalese-generator-master`의 WAV 매핑 방식을 사용해 `th`, `sh`, 문장부호, 반복 글자 생략, 질문 억양을 처리합니다.
- 음원 로드 실패 상황에서는 기존 게임 효과음을 그대로 사용합니다.
- 지원하지 않는 문자는 건너뛰고, 공백은 전용 공백 음성 조각으로 처리합니다.

## 출처

- PyAnimalese: https://github.com/hwi-middle/PyAnimalese
- 원저작자: Ju Hwijung
- 라이선스: MIT License

- animalese-generator-master: Animalese 스타일 WAV 생성 로직과 음원을 포함한 로컬 번들 소스
- 원저작자: equalo-official
- 라이선스: MIT License
