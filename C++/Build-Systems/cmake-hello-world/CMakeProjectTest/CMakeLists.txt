# CMakeList.txt : CMake project for CMakeProjectTest, include source and define
# project specific logic here.
#

# Add source to this project's executable.
find_package(SDL3 REQUIRED)

add_executable (CMakeProjectTest "CMakeProjectTest.cpp" "CMakeProjectTest.h")

if (CMAKE_VERSION VERSION_GREATER 3.12)
  set_property(TARGET CMakeProjectTest PROPERTY CXX_STANDARD 20)
endif()

# TODO: Add tests and install targets if needed.
