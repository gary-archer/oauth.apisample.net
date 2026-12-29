#!/bin/bash

#############################
# Common logic to run the API
#############################

cd "$(dirname "${BASH_SOURCE[0]}")"

#
# Delete unwanted files that Visual Studio Code generates
#
rm oauth.apisample.net.sln 2>/dev/null

#
# Build the app
#
dotnet build
if [ $? -ne 0 ]; then
  echo 'Problem encountered building the API'
  exit 1
fi

#
# Ensure that the logs folder exists
#
if [ ! -d './logs' ]; then
  mkdir './logs'
fi

#
# Run the previously built API
#
dotnet run --no-build
if [ $? -ne 0 ]; then
  echo 'Problem encountered running the API'
  exit 1
fi
