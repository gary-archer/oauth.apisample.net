#!/bin/bash

######################################################
# A script to run integration tests and output results
######################################################

cd "$(dirname "${BASH_SOURCE[0]}")"
cd test

#
# Build the test code
#
dotnet build

#
# Run the tests
#
dotnet run -trait "Category=Integration" -reporter custom
